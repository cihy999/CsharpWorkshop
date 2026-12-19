# 教材設計備註（單元 03）

- 本目錄為單元 03 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-19）：沿用同日於單元 01、02 核對之 `teach/SKILL.md` 現行版本（SHA-256 `daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`，教學原則與本專案邊界相容）及 `MISSION-FORMAT.md`／`RESOURCES-FORMAT.md`。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. 承接單元 02 的「時間切片與上下文切換」，先區分純讀取 vs 共享寫入，再用 `count++` 遺失更新與來源教材 `Transaction.IsDone` 重複轉帳兩個漸進範例，讓學生看見「看似單行／看似有旗標保護」為何依然出錯。
  2. 在共用示範專案 `RaceConditionAndCriticalSection.cs` 中，使用每請求獨立陣列槽 `_executedByRequest[requestId - 1] = true` 精準統計實際轉帳次數，避免觀測計數器本身也發生遺失更新而誤導統計結果（同時不提前引入超出範圍的 `Interlocked`）。
  3. 本單元專注看懂 Race Condition 與界定臨界區段（Critical Section）邊界，刻意保留 `// --- Critical Section Start / End ---` 註解而不提前寫 `lock`，自然銜接單元 04。
  4. 互動測驗沿用 `../assets/quiz.js`：3 題單選題選項字數相近並輪換答案位置（`b`、`a`、`c`）；1 題盤點填空題透過 `textarea`（`data-expected="R W W R"`）辨別四個欄位的存取型態。
- 尚未製作的後續單元（單元 04～06）暫不建立空連結。
