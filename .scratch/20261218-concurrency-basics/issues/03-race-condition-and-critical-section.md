# 03: 為什麼多條執行緒同時改同一筆資料會出錯？

Status: resolved
Category: enhancement

**What to build:** 完成單元 03 的教材、示範、互動短課程與速查頁，透過最小計數器與來源教材的轉帳 `IsDone` 案例重現 Race Condition，並引導學會盤點共享寫入狀態與界定臨界區段（Critical Section）。

Blocked by: 02

**相依課程 Ticket：** [02](02-concurrency-models-and-context-switching.md)

## 目標

能說明競態條件（Race Condition）在「共享資源寫入＋上下文切換」下如何發生（特別是 Check-Then-Act 檢查後修改），並能從一段多執行緒程式中指出共享寫入狀態與臨界區段邊界。

## 先備知識

單元 02 的時間切片、上下文切換與並行執行概念。

## 講解範圍

- 共享狀態分類：純讀取（無寫入）通常安全 vs 多執行緒寫入（新增、更新、刪除）會衝突。
- 拆解看似單行其實多步驟的操作（例如 `count++` 的讀取 → 加一 → 寫回）。
- Check-Then-Act（檢查後修改）交錯時序：以來源教材 `Transaction` 類別的 `IsDone` 屬性為例，模擬 3 次同時觸發轉帳，執行緒 A 讀到 `IsDone == false` 但尚未設為 `true` 時遭切走，導致重複轉帳。
- 界定**臨界區段（Critical Section）**：將「檢查 `IsDone` → 執行轉帳 → 設為 `true`」整段劃定為不可交錯區域（先不教 `lock` 寫法，專注於看懂問題與劃定邊界）。

## 示範

1. 最小共享計數器示範：多條任務各自累加固定次數，觀察最終結果小於預期總數。
2. 來源教材轉帳重複扣款重現：`Transaction`（含 `IsDone` 與 `Transfer()`）在未加鎖下同時被多個任務呼叫，搭配適當模擬延遲穩定重現重複轉帳。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含共享狀態盤點與臨界區段標示解釋題、交錯時序推演預測題，以及在指定範例中標示／調整實驗參數以觀察 Race Condition 的練習。

## Acceptance criteria

- [x] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `03` 與 `03-answer`，可建置並穩定觀察到 Race Condition 現象。
- [x] 單元 03 教材、HTML 短課程與速查頁集中於 `course/03-race-condition-and-critical-section/`，沿用 `course/assets/`。
- [x] 完整保留來源教材轉帳 `IsDone` 案例脈絡，並清楚交代純讀取 vs 共享寫入與臨界區段邊界。
- [x] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [x] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [x] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 03 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Answer

- **驗收日期**：2026-12-19
- **結案結果**：全數 6 項驗收條件通過，單元 03 於 `.scratch/20261218-concurrency-basics/` 結案（正式歸檔與知識庫索引更新留由 [Ticket 07](07-publish-course.md) 統一處理）。
- **主要產出**：
  - 共用 `net10.0` Console 專案擴充：[RaceConditionAndCriticalSection.cs](../course/sample/ConcurrencyBasicsTutorial/RaceConditionAndCriticalSection.cs)、[Program.cs](../course/sample/ConcurrencyBasicsTutorial/Program.cs)、[README.md](../course/sample/ConcurrencyBasicsTutorial/README.md)（支援 `03`、`03-answer` 與預設入口）
  - 單元 03 教材：[race-condition-and-critical-section.md](../course/03-race-condition-and-critical-section/race-condition-and-critical-section.md)、互動短課程 [0001-race-condition-and-critical-section.html](../course/03-race-condition-and-critical-section/lessons/0001-race-condition-and-critical-section.html)、速查頁 [race-condition-and-critical-section.html](../course/03-race-condition-and-critical-section/reference/race-condition-and-critical-section.html)、[RESOURCES.md](../course/03-race-condition-and-critical-section/RESOURCES.md)
- **驗證證據**：
  - **建置與程式執行（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`03` 與 `03-answer`。實測示範 1 純讀取檢查全部一致（`True`）、4 條任務各累加 100,000 次實測結果 `306,374`（遺失更新 93,626 次）；示範 2 轉帳 3 筆並行請求在 50 ms 延遲下穩定重現重複轉帳 3 次（共 `NT$3,000`，最終 `IsDone = True`）；`03-answer` 4 筆並行請求穩定重現重複轉帳 4 次（共 `NT$2,000`，唯讀金額皆為 `NT$500`，最終 `IsDone = True`）。
  - **互動邏輯與連結（通過）**：Node.js 驗證 4 組測驗表單（3 組單選＋1 組 `R W W R` 共享狀態盤點填空，含正誤答、未作答與多種分隔字元／大小寫，共 13 項斷言）全數通過；7 份檔案共 22 處本機連結與錨點檢查全數有效。
  - **範圍與索引（通過）**：本單元維持暫存教材，未加入根目錄 `README.md` 正式索引；教材與 `MISSION.md` 之「備課完成（待驗收）／待最後驗收」過時標記已同步修正。
- **驗證限制**：本輪未以自動化瀏覽器執行截圖／視覺排版檢查；HTML 頁面結構、互動邏輯與連結已透過腳本驗證，並已實際上課使用。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
- 2026-12-19：認領並完成單元 03 備課（狀態維持 `claimed`，尚未執行最後驗收結案）。
  - 已擴充共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（新增 `RaceConditionAndCriticalSection.cs`，更新 `Program.cs` 與 `README.md` 支援 `03` 與 `03-answer`），並於 `course/03-race-condition-and-critical-section/` 建立單元 03 教材（`race-condition-and-critical-section.md`、`lessons/0001-race-condition-and-critical-section.html`、`reference/race-condition-and-critical-section.html`、`MISSION.md`、`NOTES.md`、`RESOURCES.md`），沿用 `course/assets/`。
  - **建置與程式執行檢查（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`03` 與 `03-answer`。實測示範 1 純讀取一致為 `True`，4 條任務各累加 100,000 次（預期 400,000）實測結果為 `306,374`（遺失更新 93,626 次）；示範 2 轉帳 3 筆並行請求在 50 ms 模擬延遲下穩定重現重複轉帳 3 次（共 NT$3,000，最終 `IsDone = True`）；`03-answer` 4 筆並行請求穩定重現重複轉帳 4 次（共 NT$2,000，唯讀金額皆為 NT$500，最終 `IsDone = True`）。
  - **互動邏輯與本機連結檢查（通過）**：Node.js 驗證 `lessons/0001-race-condition-and-critical-section.html` 全數 4 組測驗表單（3 組單選正誤／未作答＋1 組 `R W W R` 共享狀態盤點填空，含空白／逗號／頓號／換行與大小寫容錯，共 13 項斷言）；檢查 7 份 HTML／Markdown 共 22 處本機連結與錨點全數有效。
  - **未執行項目**：本輪未在實際瀏覽器開啟 HTML 進行視覺排版與手動點擊檢查（待學生上課／最後驗收時確認）。本單元維持暫存教材，未加入根目錄 `README.md` 正式索引。
- 2026-12-19：依學生要求執行最後驗收，全數驗收條件通過，設為 `resolved` 並同步更新 [map.md](../map.md) 與教材過時狀態標記。
