# 單元 05：`lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？

> 互動短課程入口：[0001-monitor-and-dotnet-lock.html](lessons/0001-monitor-and-dotnet-lock.html) ｜ 速查頁：[monitor-and-dotnet-lock.html](reference/monitor-and-dotnet-lock.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

我們在單元 04 學會用 `private readonly object` 搭配 `lock` 保護臨界區段，但如果臨界區段裡中途拋出例外，鎖會不會永遠卡死？`lock (object)` 編譯後底層到底展開成什麼？而在 **`.NET 9 / .NET 10`（C# 13+）** 新引入的專用型別 `System.Threading.Lock` 又和傳統 `object` 鎖差在哪裡、什麼時候該用哪一種？

## 一句話先講結論

傳統 `lock (object)` 是 `System.Threading.Monitor` 搭配 `ref bool lockTaken` 與 `try/finally` 的安全語法糖，即使臨界區內拋出例外也會自動釋放鎖；而在 **`.NET 9+` / `.NET 10`（C# 13+）** 中，宣告 `private readonly Lock _lock = new();` 時，編譯器會改展開為 `using (_lock.EnterScope())`（底層以 `Lock.Scope` `ref struct` 的 `Dispose()` 釋放），兼具型別安全、不佔用物件標頭 SyncBlock 與較佳效能，但切記**不可把 `Lock` 轉型成 `object` 再拿去 `lock`**（會觸發編譯器警告 `CS9216` 並退回 `Monitor`）。

## 1. `lock (object)` 的編譯展開與 `ref bool lockTaken` 演進

依 Microsoft Learn〈The `lock` statement〉，當 `lock (x)` 的目標是傳統參考型別（例如 `object`）時，編譯器（C# 4+）會展開為：

```csharp
object __lockObj = _locker;
bool __lockWasTaken = false;
try
{
    Monitor.Enter(__lockObj, ref __lockWasTaken);
    // 臨界區段程式碼
}
finally
{
    if (__lockWasTaken)
    {
        Monitor.Exit(__lockObj);
    }
}
```

### 為什麼 C# 4+ 要演進為 `ref bool lockTaken`？

早期寫法曾把 `Monitor.Enter(_locker)` 放在 `try` 區塊之外：

1. **放在 `try` 外面的鎖洩漏風險**：如果執行緒剛成功取得鎖、卻在進入 `try` 區塊的極短瞬間發生非預期例外（例如早期 .NET 的非同步例外或記憶體不足），`finally` 完全不會執行，`Monitor.Exit` 永遠不會被呼叫，鎖就此永久洩漏卡死。
2. **放進 `try` 但沒有 `lockTaken` 的另一種錯誤**：如果單純把 `Monitor.Enter(_locker)` 移入 `try`，但取得鎖本身就失敗拋出例外（尚未真正持有鎖），`finally` 卻盲目呼叫 `Monitor.Exit(_locker)`，反而會拋出 `SynchronizationLockException`。
3. **`ref bool lockTaken` 的解法**：將 `Monitor.Enter(_locker, ref lockTaken)` 放進 `try` 內，由 Runtime 保證只要有成功取得鎖就一定會把 `lockTaken` 設為 `true`；`finally` 只在 `if (lockTaken)` 成立時呼叫 `Monitor.Exit(_locker)`，同時杜絕鎖洩漏與誤釋放。

因此，當臨界區段內的業務邏輯拋出例外時，控制權必定會經過 `finally` 釋放鎖，讓後續排隊的執行緒順利進入，不會永久卡死。

## 2. `.NET 9 / .NET 10` 新作法：`System.Threading.Lock` 與 `EnterScope()`

從 **`.NET 9`（C# 13）** 起（本課程於 **`.NET 10`** 實測），.NET 提供專為互斥鎖定設計的 `System.Threading.Lock` 類別，取代過去拿通用 `object` 當鎖的權宜做法：

```csharp
private readonly Lock _lock = new(); // 宣告明確型別 System.Threading.Lock

public void UpdateWithLockStatement()
{
    // C# 13+ 偵測目標型別為 System.Threading.Lock，不再走 Monitor，
    // 而是編譯展開為 using (_lock.EnterScope())
    lock (_lock)
    {
        // 臨界區段
    }
}

public void UpdateWithEnterScope()
{
    // 與上面的 lock (_lock) 語意等價：EnterScope() 回傳 Lock.Scope (ref struct)
    using (_lock.EnterScope())
    {
        // 離開區塊（含拋例外）時自動呼叫 Lock.Scope.Dispose() 釋放鎖
    }
}
```

### `System.Threading.Lock` 的核心優勢與常用成員

| 比較項目 | 傳統 `object` + `Monitor` | `.NET 9+` / `.NET 10` `System.Threading.Lock` |
|---|---|---|
| **編譯展開** | `Monitor.Enter(obj, ref lockTaken)` + `try/finally` | `using (_lock.EnterScope())`（`Lock.Scope` `ref struct` 的 `Dispose()`） |
| **型別安全** | 任何參考型別都能放進 `lock`，容易誤鎖業務物件 | 專用鎖型別，語意一目了然，搭配 `CS9216` 防止誤轉 |
| **底層機制與效能** | 需借用物件標頭的 SyncBlock 結構 | 獨立輕量實作、不佔用物件標頭 SyncBlock，官方建議新專案優先使用 |
| **非阻塞／逾時嘗試** | `Monitor.TryEnter(obj, timeout, ref lockTaken)` | `_lock.TryEnter()`、`_lock.TryEnter(int)`、`_lock.TryEnter(TimeSpan)`（成功時務必配對 `try/finally { _lock.Exit(); }`） |
| **診斷持有狀態** | `Monitor.IsEntered(obj)` | `_lock.IsHeldByCurrentThread` |

## 3. 重大陷阱：誤將 `Lock` 轉型成 `object`（編譯器警告 `CS9216`）

編譯器是否改用 `EnterScope()`，取決於**編譯時期看到的靜態型別是否為 `System.Threading.Lock`**。如果不小心把 `Lock` 存成 `object` 欄位或強制轉型：

```csharp
// 反例（會觸發編譯器警告 CS9216，切勿這樣寫！）
object objLock = new Lock();
lock (objLock) // CS9216：退回傳統 Monitor 鎖定！
{
    // ...
}
```

這不只是「效能變差」而已，更危險的是**鎖到不同鎖機制**：
- `lock (_lock)`（型別為 `Lock`）操作的是 `System.Threading.Lock` 內部的鎖狀態；
- `lock ((object)_lock)`（型別為 `object`）操作的是 `Monitor`（該物件標頭的 SyncBlock）。
- 如果同一段程式裡一邊寫 `lock (_lock)`、另一邊誤寫 `lock ((object)_lock)`，兩條執行緒**完全不會互斥**！

## 4. 實務選用建議

- **新專案（`.NET 9+` / `.NET 10`）**：優先使用 `private readonly Lock _lock = new();`，日常寫 `lock (_lock)`（簡潔且自動展開為 `EnterScope()`），需要逾時放棄時改用 `_lock.TryEnter(timeout)` + `try/finally { _lock.Exit(); }`。
- **既有專案或需相容舊框架（`.NET 8` 以下 / `.NET Framework`）**：理解並沿用 `private readonly object _locker = new object();` 與 `lock (_locker)`（底層即 `Monitor` + `lockTaken`）。

## 5. 實際執行觀察

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 05
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 05
```

觀察輸出時，請對照：

- **必然成立（不變量）**：
  - 示範 1（1A 手動 `Monitor` + `lockTaken` 與 1B 傳統 `lock (object)`）：第 1 筆請求在臨界區內拋出 `InvalidOperationException` 後，鎖必正確釋放，第 2、3 筆後續請求必全部成功（實際成功數各為 `2`，鎖內 `Monitor.IsEntered=True`）。
  - 示範 2（`.NET 10` `System.Threading.Lock`）：2 條使用 `lock (_lock)` 與 2 條使用 `using (_lock.EnterScope())` 的任務共用同一把鎖，累加結果必精準為 `200,000`（遺失更新 `0` 次），鎖內 `IsHeldByCurrentThread=True`、鎖外為 `False`；在 `EnterScope()` 內拋出例外後鎖必自動釋放，後續執行緒累加後必為 `200,001`。
  - 示範 3（`TryEnter`）：背景持有者持有鎖 200 ms 期間，主執行緒立即 `TryEnter()` 與 `TryEnter(40 ms)` 必回傳 `False`；`TryEnter(400 ms)` 必於釋放後成功回傳 `True`，且於 `finally` 呼叫 `Exit()` 後 `IsHeldByCurrentThread` 回到 `False`。
- **非決定性觀察**：
  - 示範 1 中請求 `#2` 與 `#3` 的完成順序與 `Thread #`，以及示範 3 `TryEnter` 等待的精確毫秒數（如 `51 ms`、`151 ms`）每次執行可能略微不同。

## 6. 修改練習與檢核

請開啟互動短課程 [0001-monitor-and-dotnet-lock.html](lessons/0001-monitor-and-dotnet-lock.html#change) 完成編譯展開診斷、解釋題與修改練習；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 05-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- 巢狀多把鎖為何會引發 Deadlock、固定加鎖順序解法，以及為何不可在 `lock` 區塊內使用 `await`：將於**單元 06**透過具逾時保護的實作與綜合演練完整說明。
- `Monitor.Wait` / `Monitor.Pulse` 條件同步與 `SemaphoreSlim` 非獨佔鎖：屬後續進階並發課程。
