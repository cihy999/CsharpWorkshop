# 單元 06：怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？

> 互動短課程入口：[0001-deadlock-and-integration.html](lessons/0001-deadlock-and-integration.html) ｜ 速查頁：[deadlock-and-integration.html](reference/deadlock-and-integration.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

前面五個單元已經讓我們能辨識閉包捕獲變數陷阱、定位共享寫入狀態，並用 `private readonly object` 或 `.NET 10` `System.Threading.Lock` 保護臨界區段。但在真實專案中，學會加鎖後最常遇到三個新問題：

1. 明明加了鎖資料沒錯，為什麼系統卻越跑越慢、所有請求都在排隊？
2. 一旦需要同時鎖定兩份資源（例如雙向轉帳），為什麼程式會突然永久卡死（Deadlock）？
3. 為什麼不能在 `lock` 區塊裡寫 `await`？遇到同時夾雜捕獲變數、Race Condition 與多鎖的綜合案例時，該如何有系統地一次修補？

## 一句話先講結論

安全且高效的鎖定遵循三個鐵律：**臨界區只包共享狀態讀寫（耗時 I/O 與無關計算移出鎖外）**、**多把鎖一律遵守全域一致的加鎖順序（如依資源 `Id` 由小到大）**、**絕不在 `lock` 內使用 `await`（編譯錯誤 `CS1996`，跨 `await` 協調交給後續課程的 `SemaphoreSlim`）**；整合實戰時再搭配「迴圈區域變數複製＋私有 `readonly` 鎖」，即可系統性修補整門課的核心並發地雷。

## 1. 臨界區要短：避免把多執行緒寫成「單線排隊」

鎖（`lock`）的本質是讓多條執行緒在臨界區內**串行化（一次只放一條通過）**。如果你把不碰共享狀態的耗時工作（例如格式組裝、日誌序列化、網路呼叫、磁碟 I/O、重度運算）也包進 `lock` 區塊，其他執行緒就得全部停在鎖外乾等。

```csharp
// 反例：把 60 ms 準備工作也包進鎖內，4 條任務被迫排隊（約 240 ms+）
lock (_lock)
{
    Thread.Sleep(60); // 無關共享狀態的耗時工作
    _completed++;
}

// 正確：耗時準備留在鎖外並行，鎖內只保留極短的共享狀態讀寫（約 60～90 ms）
Thread.Sleep(60);
lock (_lock)
{
    _completed++;
}
```

## 2. 巢狀鎖 Deadlock 成因與「全域一致加鎖順序」解法

當兩條執行緒需要同時鎖定兩把鎖，卻以**相反順序**取得時，就會形成循環等待（Deadlock）：

- 執行緒 1 持有 **Lock A**，等待 **Lock B**；
- 執行緒 2 持有 **Lock B**，等待 **Lock A**；
- 雙方都不釋放自己手上那把鎖，程式就此永久卡死。

### 安全偵測（不卡死）與根本解法

1. **安全觀測／防卡死手段**：在教學示範或需要逾時放棄的場景，可使用 `Lock.TryEnter(TimeSpan)`（或傳統 `Monitor.TryEnter`）搭配逾時與 `try/finally`，時間到拿不到第二把鎖就主動放棄並釋放第一把鎖。
2. **根本架構解法（固定加鎖順序）**：所有需要同時鎖定多份資源的程式碼，都必須遵守**全域一致的加鎖順序**。以帳戶轉帳為例，無論是 `A -> B` 還是 `B -> A`，一律先依唯一的 `Id` 排序，永遠先鎖 `Id` 較小者、再鎖 `Id` 較大者：

```csharp
if (from.Id == to.Id) return;

BankAccount first = from.Id < to.Id ? from : to;
BankAccount second = from.Id < to.Id ? to : from;

lock (first.SyncLock)
{
    lock (second.SyncLock)
    {
        if (from.Balance >= amount)
        {
            from.WithdrawUnsafe(amount);
            to.DepositUnsafe(amount);
        }
    }
}
```

如此一來，所有執行緒都沿著 `Id 1 -> Id 2` 的同一方向取鎖，**不可能形成循環等待**，從根源消除雙鎖 Deadlock。

## 3. 鎖內不可 `await` 的規則預告（編譯錯誤 `CS1996`）

無論是傳統 `Monitor`（`lock (object)`）還是 `.NET 9 / .NET 10` 的 `System.Threading.Lock`，都具有**執行緒親和性（Thread Affinity）**——由哪一條實體執行緒取得鎖，就必須由同一條執行緒釋放。

但當方法執行到 `await` 時，目前執行緒會先歸還給執行緒池，非同步工作完成後的接續程式很可能在**另一條執行緒**上恢復執行。若允許在 `lock` 內 `await`，將導致釋放鎖的執行緒與當初加鎖的執行緒不同、甚至長時間霸佔同步鎖引發嚴重死結。因此 C# 編譯器直接禁止這種寫法並回報 **編譯錯誤 `CS1996`**（*Cannot await in the body of a lock statement*）：

```csharp
// 編譯錯誤 CS1996：不可在 lock 陳述式主體內使用 await！
lock (_lock)
{
    await Task.Delay(100); // CS1996
}
```

- **原則一**：如果非同步工作不需要被鎖保護，把 `await` 移到 `lock` 區塊**外面**（先 `await` 拿到資料，再進 `lock` 快速更新共享狀態）。
- **原則二（後續課程預告）**：如果真的需要跨 `await` 維持互斥存取，請改用支援非同步等待的 **`SemaphoreSlim`**（`await _semaphore.WaitAsync()` 搭配 `try/finally { _semaphore.Release(); }`），這將在後續的 `async/await` 與進階協調課程中深入實作。

## 4. 綜合實戰案例：串聯整門課的修補檢查清單

面對一段同時存在多個並發地雷的程式（例如迴圈啟動多筆領獎或轉帳請求），可依序套用四步修補：

1. **迴圈閉包捕獲檢查（單元 01）**：`for` 迴圈內啟動 `Task.Run` 前，先以 `int requestId = i;` 建立每次迭代獨立的區域變數。
2. **盤點共享寫入與臨界區（單元 03、06）**：把 Check-Then-Act（如檢查 `!IsClaimed` → 加值 → 設 `IsClaimed = true`）完整放進臨界區，但將無關共享狀態的準備與格式化移到鎖外。
3. **選對私有鎖物件（單元 04、05）**：絕不鎖 `this`、`typeof(...)` 或字串常值；舊專案用 `private readonly object _locker = new();`，`.NET 9+ / .NET 10` 新專案優先用 `private readonly Lock _lock = new();`（切勿轉型為 `object` 觸發 `CS9216`）。
4. **多鎖順序與非同步邊界檢查（單元 06）**：只要需要同時持有多把鎖，一律建立全域一致的加鎖順序（如依 `Id` 排序）；絕不在 `lock` 內寫 `await`。

## 5. 實際執行觀察

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 06
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 06
```

觀察輸出時，請對照：

- **必然成立（不變量）**：
  - 示範 1（1A vs 1B）：完成筆數皆必為 `4`，且將 60 ms 準備移出鎖外後，1B 總耗時顯著低於 1A（1A 約 250～300 ms，1B 約 60～90 ms）。
  - 示範 2（2A vs 2B）：2A 相反順序加鎖的兩條任務必於 `300 ms` 逾時偵測到互等並安全結束（`taskAB 逾時=True`、`taskBA 逾時=True`），不會卡死終端機；2B 改依帳戶 `Id` 由小到大加鎖後，雙向轉帳必全部完成且餘額必精準為 `A=950`、`B=1,050`、總額守恆 `2,000`。
  - 示範 3（3B 傳統 `object` 鎖與 3C `.NET 10` `Lock`）：排序後請求編號必精準為 `[0, 1, 2, 3, 4, 5]`（各一次），實際發放次數必精準為 `1` 次、餘額 `500` 金幣且 `IsClaimed=True`。
- **非決定性觀察**：
  - 示範 3A（Before 問題版）常觀察到編號全為 `6` 且多條執行緒同時通過 `!IsClaimed` 造成重複發放（實際發放次數與餘額隨交錯時機而異），各步驟的 `Thread #` 與耗時毫秒數每次執行可能略微不同。

## 6. 修改練習與檢核

請開啟互動短課程 [0001-deadlock-and-integration.html](lessons/0001-deadlock-and-integration.html#change) 完成綜合診斷、解釋題與修改練習；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 06-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- `SemaphoreSlim.WaitAsync()`、`async/await` 狀態機、`CancellationToken` 與 `System.Threading.Channels`：留待後續的「非同步與進階並發協調」課程深入探討。
- 本單元備課狀態：備課完成（待驗收）；六個主線單元全數驗收後將由 Ticket 07 提煉正式速查文章歸檔。
