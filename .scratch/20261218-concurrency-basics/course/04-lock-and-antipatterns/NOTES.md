# 教材設計備註（單元 04）

- 本目錄為單元 04 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-19）：沿用同日於單元 01～03 核對之 `teach/SKILL.md` 現行版本（SHA-256 `daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`，教學原則與本專案邊界相容）及 `MISSION-FORMAT.md`／`RESOURCES-FORMAT.md`。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. 承接單元 03 的 `count++` 與 `Transaction.IsDone` 臨界區段，先簡要定位獨佔鎖定（Exclusive）與非獨佔鎖定（Non-exclusive），再用 `private readonly object` + `lock` 修正並連續 3 輪驗證不變量。
  2. 在共用示範專案 `LockAndAntipatterns.cs` 中，額外設計「實例鎖 vs 靜態鎖」對照（兩筆不同訂單平行各自執行 1 次轉帳，再以獨立的 `s_globalLock` 保護靜態總筆數，刻意不將兩把鎖巢狀嵌套，為單元 06 預留良好習慣）。
  3. 三大反模式示範提供可觀測證據：`object.ReferenceEquals` 驗證跨類別相同字串常值受字串留用池共用、`typeof(...)` 行程全域單例，以及 `ManualResetEventSlim` + `Stopwatch` 穩定觀測外部 `lock(account)` 250 ms 直接阻塞內部 `lock(this)` 的 `Deposit` 方法，且安全結束不卡死。
  4. 互動測驗沿用 `../assets/quiz.js`：3 題單選題選項字數相近並輪換答案位置（`c`、`a`、`b`）；1 題鎖定選型與反模式診斷填空題透過 `textarea`（`data-expected="I S X X"`）檢核實例鎖、靜態鎖與反模式辨識。
- 尚未製作的後續單元（單元 05～06）暫不建立空連結。
