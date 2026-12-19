# 教材設計備註（單元 02）

- 本目錄為單元 02 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-19）：沿用同日於單元 01 核對之 `teach/SKILL.md` 現行版本（SHA-256 `daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`，教學原則與本專案邊界相容）及 `MISSION-FORMAT.md`／`RESOURCES-FORMAT.md`。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. 先建立「CPU 密集 vs I/O 密集」判準，再展開多執行緒（ThreadPool）、平行處理、非同步（僅概念定位，不展開 `async/await` 狀態機）與響應式四大模型，並刻意保留「單執行緒」作為基準對照。
  2. 以 `Environment.ProcessorCount` 與 `Environment.CurrentManagedThreadId` 搭配超過核心數的分段 `Task.Run` 示範，讓學生直接看到步驟交錯與 ThreadPool 重複利用執行緒，自然銜接單元 03 的 Race Condition。
  3. 互動測驗沿用 `../assets/quiz.js`：單選題選項字數相近並輪換答案位置（`a`、`b`、`c`）；情境分類題透過 `textarea`（`data-expected="P A R S"`）驗證四種情境選型。
- 尚未製作的後續單元（單元 03～06）暫不建立空連結。
