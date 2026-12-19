# 教材設計備註（單元 01）

- 本目錄為單元 01 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-19）：
  - `teach/SKILL.md` 實測 SHA-256：`daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`（與基準表不同，已重讀現行原檔確認教學原則與本專案邊界相容）。
  - `teach/MISSION-FORMAT.md` 與 `teach/RESOURCES-FORMAT.md` SHA-256 與基準表一致。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. 先用單執行緒 `List<Action>` 讓學生看到固定輸出 `5 5 5 5 5`，建立「閉包捕獲變數本身」的因果模型。
  2. 再帶入 `Task.Run`、`Task.WaitAll`、`Thread` 最小必要介紹，展示並行迴圈陷阱與 `var temp = i;` 解法，並簡要對照 C# 5+ `foreach`。
  3. 預測題刻意拆成「單執行緒固定輸出」與「並行不變量判斷」，避免誤把非決定性排程順序當成固定答案。
- 尚未製作的後續單元（單元 02～06）暫不建立空連結。
