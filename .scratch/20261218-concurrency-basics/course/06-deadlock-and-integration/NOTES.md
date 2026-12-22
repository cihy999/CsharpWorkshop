# 教材設計備註（單元 06）

- 本目錄為單元 06 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-22）：沿用單元 01～05 已核對之 `teach/SKILL.md` 現行版本（SHA-256 `daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`，教學原則與本專案邊界相容）及 `MISSION-FORMAT.md`／`RESOURCES-FORMAT.md`。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. **臨界區要短（示範 1）**：用 4 條任務各執行 60 ms 準備工作對照「包進鎖內串行化（約 250～300 ms）」vs「移出鎖外並行、鎖內只累加計數（約 60～90 ms）」，直覺展示縮短臨界區的效益。
  2. **安全退出的雙鎖 Deadlock 與固定加鎖順序（示範 2）**：2A 以兩把 `System.Threading.Lock` 搭配 `ManualResetEventSlim` 確保雙方各自取得第一把鎖，再以 `TryEnter(300 ms)` 穩定重現互等逾時並安全退出（絕不卡死終端機）；2B 以帳戶 `Id` 排序（一律先鎖較小 `Id`、再鎖較大 `Id`）展示雙向轉帳順利完成且總金額守恆。
  3. **鎖內不可 `await` 預告（`CS1996`）**：明確說明 `Monitor` 與 `System.Threading.Lock` 的執行緒親和性限制與編譯錯誤 `CS1996`，給出「移出鎖外」與「後續課程改用 `SemaphoreSlim`」兩個方向；反例僅列於教材，維持共用專案 `0 警告、0 錯誤`。
  4. **綜合實戰案例（示範 3 與 `06-answer`）**：示範 3 以遊戲一次性領獎對照 Before（迴圈捕獲 `i` ＋ 未加鎖 Check-Then-Act，搭配 `ManualResetEventSlim` 穩定重現多條執行緒同時通過檢查與編號全為 `6`）vs After（傳統 `object` 鎖與 `.NET 10` `System.Threading.Lock` 雙版本）；`06-answer` 則讓學生一次修補雙向玩家交易中的四個地雷（捕獲變數、固定鎖序、短臨界區與 `.NET 10` `Lock`）。
  5. 互動測驗沿用 `../assets/quiz.js`：3 題單選題選項字數相近並輪換答案位置（`c`、`a`、`b`）；1 題綜合診斷填空題透過 `textarea`（`data-expected="C D A L"`）一次串聯單元 01～06 核心地雷辨識。
- 本單元為主線最後一單元；正式歸檔工作保留於 Ticket 07，不於本單元修改根目錄 `README.md`。
