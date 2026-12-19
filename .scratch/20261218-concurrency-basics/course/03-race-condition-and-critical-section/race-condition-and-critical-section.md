# 單元 03：為什麼多條執行緒同時改同一筆資料會出錯？

> 互動短課程入口：[0001-race-condition-and-critical-section.html](lessons/0001-race-condition-and-critical-section.html) ｜ 速查頁：[race-condition-and-critical-section.html](reference/race-condition-and-critical-section.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

我們在單元 02 看到時間切片與上下文切換會把工作在中途打斷；當多條執行緒同時存取同一筆共享資料時，為什麼有時候完全沒事，有時候卻會算錯總數、甚至把一筆轉帳重複扣款三次？又該怎麼界定必須保護的程式碼範圍？

## 一句話先講結論

當多條執行緒同時對同一份共享資料執行**寫入**（新增、更新、刪除），且操作包含多個可被上下文切換打斷的步驟（例如 `count++` 或「先檢查再修改」的 Check-Then-Act）時，最終結果會取決於不可預測的排程交錯順序——這就是**競態條件（Race Condition）**；要解決它，第一步是盤點所有共享寫入狀態，並把必須不可交錯的整段流程界定為**臨界區段（Critical Section）**。

## 1. 共享狀態分類：純讀取 vs 共享寫入

依 Microsoft Learn〈Synchronizing Data for Multithreading〉與〈Managed Threading Best Practices〉，.NET 型別預設**不是**執行緒安全的，但不是所有共享資料都會出事，關鍵在於**有沒有寫入**：

| 共享存取型態 | 是否會發生競態條件？ | 原因說明 |
|---|---|---|
| **純讀取（Read-only / Immutable）** | 通常安全 | 資料建立後沒有任何執行緒會修改（例如常數、`readonly` 不可變設定、唯讀屬性），大家同時讀到的都是同一份一致的值。 |
| **共享寫入（新增、更新、刪除）** | **會衝突** | 只要有執行緒在寫入（無論多寫或讀寫並存），另一條執行緒可能讀到過期值，或兩條執行緒彼此覆蓋對方的寫入結果。 |

> **最安全的防禦心法**：能不共享可變狀態，就不要共享；若必須共享且涉及寫入，就一定要明確劃定臨界區段並同步（單元 04 將介紹 `lock`）。

## 2. 拆解「看似單行其實多步驟」的 `count++`

在 C# 寫 `sharedCount++` 看起來只有一行，但依 Microsoft Learn〈`System.Threading.Interlocked`〉說明，在多數 CPU 架構下，遞增並**不是**不可分割的原子操作，而是三個步驟的 **Read-Modify-Write（讀取 → 修改 → 寫回）**：

1. **讀取（Read）**：從記憶體載入目前的值到 CPU 暫存器（例如讀到 `10`）。
2. **修改（Modify）**：把暫存器的值加 1（算出 `11`）。
3. **寫回（Write）**：把 `11` 存回記憶體。

當執行緒 A 與執行緒 B 在同一瞬間讀到 `10`，兩邊各自算出 `11` 再先後寫回記憶體，記憶體裡最終只會是 `11` 而不是 `12`——其中一次累加就這樣憑空消失（**遺失更新，Lost Update**）。

## 3. Check-Then-Act 交錯時序：轉帳 `IsDone` 重複扣款案例

除了 `count++`，實務上更常踩到的是 **Check-Then-Act（檢查後修改）**。沿用來源教材的 `Transaction` 轉帳案例（原片以 `Task.Factory.StartNew` 模擬連續點擊 3 次，本課統一以 `Task.Run` 啟動）：

```csharp
if (!IsDone) // ① Check：檢查是否還沒轉帳
{
    Thread.Sleep(50); // 模擬轉帳處理耗時（上下文切換／多核心交錯視窗）
    Console.WriteLine($"完成轉帳 NT${TransferAmount:N0}！"); // ② Act：執行轉帳
    IsDone = true; // ③ Update：標記為已完成
}
```

看看 3 條執行緒同時呼叫 `Transfer()` 時會發生什麼事：

| 時間點 | 執行緒 A（請求 #1） | 執行緒 B（請求 #2） | 執行緒 C（請求 #3） | 共享欄位 `IsDone` |
|---|---|---|---|---|
| T1 | 讀到 `IsDone == false`，進入 `if` | — | — | `false` |
| T2 | 正在處理轉帳（尚未寫回 `true`） | 讀到 `IsDone == false`，也進入 `if` | — | `false` |
| T3 | 正在處理轉帳 | 正在處理轉帳 | 讀到 `IsDone == false`，也進入 `if` | `false` |
| T4 | 完成轉帳並設 `IsDone = true` | 完成轉帳並設 `IsDone = true` | 完成轉帳並設 `IsDone = true` | `true` |

結果：**雖然程式跑完後 `IsDone` 確實是 `true`，但轉帳已經被重複執行了 3 次（扣款 3 倍）！**

## 4. 界定臨界區段（Critical Section）

依 Microsoft Learn〈Overview of Synchronization Primitives〉，**臨界區段（Critical Section）**是指「存取或更新共享資源、同一時間只能允許單一執行緒進入」的程式碼區塊。

在劃定 `Transaction.Transfer()` 的臨界區段邊界時，有一個最關鍵的原則：

- **必須從「檢查條件（`if (!IsDone)`）」一路包到「寫回狀態（`IsDone = true`）」結束**。
- **常見錯誤**：只保護 `IsDone = true` 那一行，沒有把 `if (!IsDone)` 包進來。這樣多條執行緒還是會同時通過檢查，重複扣款依然會發生！
- **不需要包進來的部分**：與共享寫入無關的純讀取設定（如唯讀的 `TransferAmount`）或純區域變數準備工作。

> 本單元先專注「看懂交錯成因」與「正確劃定臨界區段邊界」，刻意不提前寫 `lock` 語法；下一課（單元 04）就會接續用 `lock` 保護這個臨界區段並驗證轉帳只執行一次。

## 5. 實際執行觀察

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 03
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 03
```

觀察輸出時，請對照：

- **必然成立（不變量）**：
  - 示範 1：4 條任務讀取共享常數必全部一致（`True`）；共享寫入計數器最終結果必然 `<= 400,000`。
  - 示範 2：3 筆並行轉帳結束後，最終 `IsDone` 必為 `True`。
- **非決定性觀察**：
  - 示範 1：遺失更新的次數每次執行不同（實測多核心環境常落在數萬至數十萬次之間）。
  - 示範 2：在 50 ms 模擬處理延遲下，通常會穩定看到 3 筆請求全部通過 `if (!IsDone)` 並重複轉帳 3 次（共 `NT$3,000`），且請求交錯順序與 `Thread #` 每次可能不同。

## 6. 修改練習與檢核

請開啟互動短課程 [0001-race-condition-and-critical-section.html](lessons/0001-race-condition-and-critical-section.html#change) 完成共享狀態盤點、交錯時序推演、修改練習與解釋題；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 03-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- `System.Threading.Interlocked`：針對單一整數計數器的原子操作（如 `Interlocked.Increment`），可在不使用完整 `lock` 的情況下避免 `count++` 遺失更新（屬進階同步原語，留待後續課程）。
- 記憶體模型與 `volatile`：在沒有同步原語的情況下，CPU 快取與編譯器最佳化也可能導致跨執行緒看不到最新寫入（Visibility 問題）；單元 04～05 使用的 `lock`／`Monitor`／`System.Threading.Lock` 會一併提供互斥與記憶體可見性保證。
