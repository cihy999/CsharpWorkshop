# 並發基礎與鎖定安全學習地圖

目前階段：單元 01、02、03、04、05 已驗收結案；單元 06（[06-deadlock-and-integration.md](issues/06-deadlock-and-integration.md)）已解除阻擋，可依指示開始備課。

## Notes

- 流程：確認學習地圖 → 編寫教材 spec → 拆分課程 Ticket → 逐單元備課與最後驗收 → 正式歸檔。
- 地圖描述教材的概念與相依關係，不記錄個人學習進度。
- 來源素材對應學習清單順位 1～3，已複製四份參考摘要至本工作區 `references/`（不依賴外部本機路徑，支援跨裝置同步）：
  - [Captured Variables 摘要](references/summary-The-how-to-of-Concurrency-in-CSharp-Episode-1-Captured-Variables.md)
  - [Race Condition, critical section and lock 摘要](references/summary-Race-Condition-critical-section-and-lock-in-CSharp.md)
  - [Advanced C# multithreading with Task synchronization 摘要](references/summary-Advanced-CSharp-multithreading-with-Task-synchronization.md)
  - [Master C# async/await with Concurrency 摘要（模組一：並行架構與四大類型辨析）](references/summary-Master-CSharp-asyncawait-with-Concurrency-Like-a-Senior.md)

## Decisions-so-far

2026-12-18 完成兩輪訪談並確認全數建議：

- **Q1／學習終點與整合案例（選 A）**：學完能辨識迴圈閉包捕獲陷阱與共享狀態的 Race Condition，劃定臨界區段，並正確使用 `lock`（避開反模式與基本 Deadlock）修正多執行緒重複操作。整合案例沿用來源教材的「重複點擊轉帳（`IsDone` 檢查後修改）」，並於需要時搭配遊戲情境變體練習。
- **Q2／`Task` 與執行緒的先備邊界（選 A）**：對 `Task.Run`、`Task.WaitAll`（及少量 `Thread` 對照）只做最小必要介紹，當作啟動多個並行工作的工具即可；TPL、`Task.Factory.StartNew`、`TaskScheduler` 深入與 `ValueTask` 留給後續課程（方案 B）。
- **Q3／`.NET 9/10` `System.Threading.Lock`（選 A + 追加 .NET 10 新作法）**：主線以傳統 `private readonly object` + `lock` + `Monitor.Enter(locker, ref lockTaken)` 為主，並於單元 05 明確納入 `.NET 9 / .NET 10` 的 `System.Threading.Lock` 與 `EnterScope()` 新作法、差異與選用時機。
- **Q4／教材形式與驗收標準（沿用）**：單一 `net10.0` 共用 Console 專案（明確 `Program` 類別與 `static void Main(string[] args)`）、各單元 HTML 互動短課程與速查頁；採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」；驗收能力為解釋、預測輸出與修改小範例。目錄沿用 `prepare-course` 新結構：`course/sample/ConcurrencyBasicsTutorial/`、`course/assets/`、`course/<NN>-<slug>/`。
- **Q5／單元切分**：6 個主線單元＋1 張正式歸檔與輸出收尾票（Ticket 07）。
- **Q6／Deadlock 示範深度（選 A）**：單元 06 提供可觀測且安全退出（具逾時保護）的最小雙鎖互等示範，重點在辨識成因與固定加鎖順序解法。
- **Q7／工作區與專案命名**：暫存目錄 `.scratch/20261218-concurrency-basics/`、共用專案 `ConcurrencyBasicsTutorial`、未來正式歸檔目標為 `docs/topics/concurrency/` 與 `samples/concurrency/ConcurrencyBasicsTutorial/`。
- **單元 01 已結案（2026-12-19）**：建立共用 `net10.0` 專案 `ConcurrencyBasicsTutorial`、共用 HTML 資源 `course/assets/`，並完成捕獲變數與並行迴圈陷阱教材、互動短課程與速查頁；已通過建置實測、互動邏輯與連結檢查（見 [Ticket 01](issues/01-captured-variables.md)）。
- **單元 02 已結案（2026-12-19）**：擴充共用專案 `ConcurrencyBasicsTutorial` 支援 `02` 與 `02-answer`，完成 .NET 四大並行模型地圖（CPU vs I/O 負載）與有限核心／時間切片／上下文切換教材、互動短課程與速查頁；已通過建置實測、互動邏輯與連結檢查（見 [Ticket 02](issues/02-concurrency-models-and-context-switching.md)）。
- **單元 03 已結案（2026-12-19）**：擴充共用專案 `ConcurrencyBasicsTutorial` 支援 `03` 與 `03-answer`，完成純讀取 vs 共享寫入、`count++` 遺失更新、轉帳 `IsDone` Check-Then-Act 重複扣款重現與臨界區段界定教材、互動短課程與速查頁；已通過建置實測、互動邏輯與連結檢查（見 [Ticket 03](issues/03-race-condition-and-critical-section.md)）。
- **單元 04 已結案（2026-12-19）**：擴充共用專案 `ConcurrencyBasicsTutorial` 支援 `04` 與 `04-answer`，完成獨佔鎖定與 `lock` 修正計數器／轉帳案例、實例鎖 vs 靜態鎖與 `readonly` 必要性，以及 `lock(this)`／`lock(typeof(...))`／`lock("string")` 三大反模式教材、互動短課程與速查頁；已通過建置實測、互動邏輯與連結檢查（見 [Ticket 04](issues/04-lock-and-antipatterns.md)）。
- **單元 05 已結案（2026-12-22）**：擴充共用專案 `ConcurrencyBasicsTutorial` 支援 `05` 與 `05-answer`，完成傳統 `lock (object)` 展開為 `Monitor.Enter(..., ref lockTaken)` + `try/finally` 例外釋放對照，以及 `.NET 9 / .NET 10` `System.Threading.Lock`（`EnterScope()`、`TryEnter`、`IsHeldByCurrentThread` 與 `CS9216` 警告陷阱）教材、互動短課程與速查頁；已通過建置實測、互動邏輯與連結檢查（見 [Ticket 05](issues/05-monitor-and-dotnet-lock.md)）。

## 完整學習地圖（已確認）

學習終點：能辨識閉包捕獲變數陷阱與共享狀態的 Race Condition，界定臨界區段，並正確運用 `lock`（含 `.NET 10` `System.Threading.Lock`）與安全鎖定慣例修正並發問題。

| 順序 | 主要問題 | 概念與示範範圍 |
|---|---|---|
| 1 | 為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？ | 閉包捕獲「變數本身」（先單執行緒示範）、`Task.Run`／`Thread` 最小介紹、`var temp = i;` 解法、`TaskScheduler` 不保證執行順序 |
| 2 | 四種「並行」差在哪？上下文切換為什麼會打斷流程？ | 多執行緒／平行處理／非同步／響應式四大模型、CPU vs I/O 區分、有限核心與時間切片、上下文切換與導入並行的代價 |
| 3 | 為什麼多條執行緒同時改同一筆資料會出錯？ | 共享寫入 vs 純讀取、「檢查後修改」交錯重現（計數器與轉帳 `IsDone` 重複扣款案例）、盤點共享狀態與界定臨界區段 |
| 4 | 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？ | 獨佔鎖概念、`private readonly object`（實例鎖 vs 靜態鎖）、用 `lock` 修正轉帳案例、三大反模式（`this`、`typeof`、字串留用池） |
| 5 | `lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？ | `Monitor.Enter(locker, ref lockTaken)` + `try/finally` + 舊版鎖洩漏風險；`.NET 9/10` `System.Threading.Lock` 與 `EnterScope()` 新作法與選用時機 |
| 6 | 怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？ | 臨界區要短、巢狀鎖 Deadlock 成因與固定順序解法（具逾時安全退出示範）、不可在 `lock` 內 `await` 預告；綜合演練：結合捕獲變數修正＋轉帳／遊戲領獎防重複發放 |

先備主線依表中順序安排；TPL 深入、`async/await` 狀態機、`CancellationToken`、`SemaphoreSlim` 等留待後續並發課程，不提前混入主線。

## 決策樹

- 學習目標與整合案例（已確認，Q1）
- 先備與版本邊界（已確認）
  - `Task`／`Thread` 最小必要範圍（已確認，Q2）
  - 傳統 `object`/`Monitor` 與 `.NET 9/10` `System.Threading.Lock` 比重（已確認，Q3）
- 教材組織與驗收（已確認）
  - 互動課程、速查頁與共用 Console 專案結構（已確認，Q4、Q7）
  - 6 單元＋1 歸檔票切分與 Deadlock 示範深度（已確認，Q5、Q6）

## Fog

- 完整學習地圖、spec 與 7 張 Ticket 均已確認，沒有待決的主線範圍問題。教材工作可由 Ticket 01 開始。

## 課程 Ticket 索引

| Ticket | 主要問題 | Blocked by |
|---|---|---|
| [01](issues/01-captured-variables.md) | 為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？ | 無 |
| [02](issues/02-concurrency-models-and-context-switching.md) | 四種「並行」差在哪？上下文切換為什麼會打斷流程？ | 01 |
| [03](issues/03-race-condition-and-critical-section.md) | 為什麼多條執行緒同時改同一筆資料會出錯？ | 02 |
| [04](issues/04-lock-and-antipatterns.md) | 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？ | 03 |
| [05](issues/05-monitor-and-dotnet-lock.md) | `lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？ | 04 |
| [06](issues/06-deadlock-and-integration.md) | 怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？ | 01, 04, 05 |
| [07](issues/07-publish-course.md) | 整套課程如何歸入正式知識庫？ | 01, 02, 03, 04, 05, 06 |

## Comments

- 2026-12-18：完成兩輪訪談（Q1–Q7），確認 6 單元＋1 歸檔票的學習地圖、spec 與票卡拆分；尚未開始 Ticket 01 備課。
