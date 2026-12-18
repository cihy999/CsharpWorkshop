# 並發基礎與鎖定安全主線教材 spec

Status: ready-for-agent
Category: enhancement

確認日期：2026-12-18（Asia/Taipei）

## Problem Statement

本專案目前尚未建立並發與多執行緒領域的知識庫與教材。在進入 `Task` 深入、`async/await` 與進階協調原語前，學生容易在三個基礎環節踩坑：

1. 在迴圈中搭配 Lambda 啟動背景工作時誤觸閉包捕獲變數陷阱。
2. 混淆多執行緒、平行處理、非同步與響應式模型，且未理解上下文切換如何引發 Race Condition。
3. 雖然看過 `lock` 語法，但不清楚如何界定臨界區段、為何不能鎖 `this`／`typeof`／字串、底層 `Monitor` 與 `lockTaken` 如何防止鎖洩漏，以及 `.NET 9 / .NET 10` 新引入的 `System.Threading.Lock` 該如何使用。

需要一套由淺入深、可實際執行觀察交錯與修正效果的教材，支持解釋行為、預測輸出與修改小範例。

## Solution

依已確認的 [學習地圖](map.md)，於 `.scratch/20261218-concurrency-basics/` 建立一套 6 個主線單元的互動教材與單一共用 `net10.0` Console 示範專案（`ConcurrencyBasicsTutorial`），最後以第 7 張收尾 Ticket 提煉正式速查知識文章歸入 `docs/topics/concurrency/` 與 `samples/concurrency/ConcurrencyBasicsTutorial/`。

每單元以一個主要問題為中心，採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後另設預設收合的解答區；同時提供獨立速查頁。

## User Stories

1. As a 學生, I want 先用單執行緒 Lambda 觀察閉包捕獲「變數本身」, so that 我能理解這不是多執行緒專屬的怪現象。
2. As a 學生, I want 在 `for` 迴圈中重現 `Task.Run`（與 `Thread`）印出相同值的問題並用區域變數修正, so that 我寫並行迴圈時不會踩捕獲變數地雷。
3. As a 學生, I want 觀察修正捕獲變數後的輸出順序仍不固定, so that 我不會誤以為並行任務會照建立順序執行。
4. As a 學生, I want 區分多執行緒、平行處理、非同步與響應式四大並行模型及 CPU／I/O 負載差異, so that 我知道什麼情境才該引入多執行緒。
5. As a 學生, I want 理解有限核心、時間切片與上下文切換如何打斷流程, so that 我能推演共享狀態被交錯改寫的成因。
6. As a 學生, I want 透過可重現的計數器與轉帳 `IsDone` 重複扣款範例親眼看到 Race Condition, so that 我能學會盤點共享寫入狀態並劃定臨界區段。
7. As a 學生, I want 用 `private readonly object` 與 `lock` 修正重複轉帳並對照實例鎖與靜態鎖, so that 我能正確保護共享狀態。
8. As a 學生, I want 理解 `lock(this)`、`lock(typeof(...))` 與 `lock("string")` 為何是反模式, so that 我不會寫出會被外部干擾或跨處衝突的鎖。
9. As a 學生, I want 了解 `lock` 如何展開為 `Monitor.Enter(locker, ref lockTaken)` 與 `try/finally`, so that 我明白例外發生時為何不會洩漏鎖。
10. As a 學生, I want 學會 `.NET 9 / .NET 10` 的 `System.Threading.Lock` 與 `EnterScope()` 新作法並比較傳統 `object` 鎖, so that 我在現代 .NET 專案能選用正確寫法。
11. As a 學生, I want 透過具逾時保護的雙鎖互等示範理解 Deadlock 成因與固定加鎖順序解法, so that 我能在寫多把鎖時避開死結。
12. As a 學生, I want 在綜合案例中同時修正迴圈捕獲變數與共享狀態競爭（轉帳／遊戲領獎防重複發放）, so that 我能把整套觀念串起來實際應用。
13. As a 講師, I want 每張課程 Ticket 明確列出目標、先備、範圍、示範、練習與驗收條件, so that 我能按相依關係逐單元備課並驗收。
14. As a 知識庫讀者, I want 課程完成後提煉出符合速查格式的正式文章並更新 `README.md` 索引, so that 我日後能快速查詢與回憶。

## Implementation Decisions

- **暫存目錄與獨立結構**（遵循 `prepare-course` 規範）：
  - `course/sample/ConcurrencyBasicsTutorial/`：跨單元共用 `net10.0` Console 專案，使用明確 `Program` 類別與 `static void Main(string[] args)`，依單元代碼（`01`、`01-answer` 等）切換範例。
  - `course/assets/`：跨單元共用 HTML 樣式與互動腳本（`course.css`、`quiz.js`）。
  - `course/<NN>-<slug>/`：各單元 Markdown 草稿、HTML 短課程（`lessons/`）、速查頁（`reference/`）與單元備註。
- **主線順序與邊界**：

| 單元 | 主要問題 | 必要內容 |
|---|---|---|
| 1 | 為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？ | 單執行緒閉包捕獲示範、`Task.Run`／`Task.WaitAll`／`Thread` 最小介紹、迴圈捕獲陷阱、`var temp = i;` 解法、`TaskScheduler` 不保證順序 |
| 2 | 四種「並行」差在哪？上下文切換為什麼會打斷流程？ | 多執行緒／平行處理／非同步／響應式四大模型、CPU vs I/O 區分、有限核心與時間切片、上下文切換與並行代價 |
| 3 | 為什麼多條執行緒同時改同一筆資料會出錯？ | 共享寫入 vs 純讀取、「檢查後修改」交錯重現（計數器與轉帳 `IsDone` 重複扣款）、盤點共享狀態與界定臨界區段 |
| 4 | 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？ | 獨佔鎖概念、`private readonly object`（實例鎖 vs 靜態鎖）、修正轉帳案例、三大反模式（`this`、`typeof`、字串留用池） |
| 5 | `lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？ | `Monitor.Enter(locker, ref lockTaken)` + `try/finally` + 舊版鎖洩漏風險；`.NET 9/10` `System.Threading.Lock` 與 `EnterScope()` 新作法與選用時機 |
| 6 | 怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？ | 臨界區要短、巢狀鎖 Deadlock 成因與固定順序解法（具逾時安全退出示範）、不可在 `lock` 內 `await` 預告；綜合演練（捕獲變數＋轉帳／遊戲領獎防重複發放） |

- **先備與延伸界線**：
  - `Task.Run`、`Task.WaitAll` 與 `Thread` 僅作最小必要介紹；TPL 演進、`Task.Factory.StartNew`、`ValueTask`、`async/await` 狀態機、`CancellationToken`、`SemaphoreSlim` 皆屬後續課程，不在主線展開。
  - `.NET 9 / .NET 10` 的 `System.Threading.Lock` 與傳統 `object` + `Monitor` 皆需查證 Microsoft Learn 官方文件並標示適用版本（`.NET 9+` / `.NET 10`）。
- **歸檔與暫存政策**：
  - 各單元可在暫存工作區內完成並結案；正式歸檔由 [Ticket 07](issues/07-publish-course.md) 追蹤，不阻擋單元結案。
  - 正式歸檔時依 `docs/agents/kb-rules.md` 提煉精簡速查文章歸入 `docs/topics/concurrency/`、範例歸入 `samples/concurrency/ConcurrencyBasicsTutorial/`，更新 `README.md` 並通過 `scripts/check-kb.ps1`。
  - 互動課程與學生個人筆記（`notes/note-*.md`）可保留於非 `main` 分支的 `.scratch/`；合併 `main` 前須排除 `.scratch/`。

## Testing Decisions

- **驗證入口**：以共用 Console 專案的建置結果、各單元示範與參考解執行輸出、HTML 互動回饋邏輯與本機連結／錨點檢查為主。
- **非決定性並發輸出的驗證原則**：
  - 並行輸出（例如 `TaskScheduler` 順序、Race Condition 交錯結果）具非決定性；教材與驗證須明確區分「**必然成立的不變量**」（如修正後每個索引恰好出現一次、加鎖後轉帳只執行一次且最終餘額正確、Deadlock 逾時示範能安全結束不卡死）與「**每次可能不同的排程順序**」。
  - Race Condition 重現範例應設計適當的模擬延遲或重複次數，確保在一般開發機上可穩定觀察到交錯問題；Deadlock 示範必須具備逾時保護（如 `Monitor.TryEnter` 或 `Lock.TryEnter` 搭配合理 timeout），確保執行驗證不會永久卡住。
- **題目驗證**：每單元包含解釋題判準、預測題與修改練習參考解；修改題參考解必須可建置並實際執行驗證。
- **技術查證**：正式技術敘述均須查證 Microsoft Learn / .NET 官方文件或原始碼，記錄來源、適用版本與驗證日期（寫入 `RESOURCES.md`）。

## Out of Scope

- 不深入 TPL 內部排程、`Task.Factory.StartNew` 選項、`ValueTask`、`async/await`、`SynchronizationContext`、`CancellationToken`、`TaskCompletionSource`、`SemaphoreSlim`、`Interlocked`／無鎖程式設計（留待後續課程或補充閱讀）。
- 不建立正式效能基準（BenchmarkDotNet）專案或進階記憶體模型（memory barrier / volatile）專題。
- 不升級或改動本專案其他既有範例。
- 不建立個人學習進度表或學生能力紀錄。
