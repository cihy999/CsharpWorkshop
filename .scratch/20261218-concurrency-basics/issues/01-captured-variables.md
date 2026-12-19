# 01: 為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？

Status: resolved
Category: enhancement

**What to build:** 建立本課程共用的 `net10.0` Console 示範專案（`ConcurrencyBasicsTutorial`）與共用 HTML 資源（`course/assets/`），並完成單元 01 的教材、示範、互動短課程與速查頁，解析 Lambda 閉包捕獲變數的機制、並行迴圈陷阱與區域暫存變數解法。

Blocked by: None

**相依課程 Ticket：** None (can start immediately)

## 目標

能解釋 Lambda 閉包捕獲「外部變數本身」而非建立當下的值，辨識 `for` 迴圈啟動並行任務時的捕獲陷阱並以區域暫存變數修正，同時理解並行排程不保證輸出順序。

## 先備知識

基本 `for` 迴圈、委派與 Lambda 基礎（參考專案既有 `Delegates` 筆記）；`Task.Run`、`Task.WaitAll` 與 `Thread` 由本單元做最小必要介紹。

## 講解範圍

- 單執行緒下的 Lambda 閉包捕獲：先用 `List<Action>` 延遲呼叫示範「執行時才讀取外部變數最新值」，釐清這不是多執行緒專屬問題。
- 最小必要並行啟動工具：`Task.Run`、`Task.WaitAll`（以及少量 `Thread` 對照），不提前展開 TPL／ThreadPool 深入細節。
- 並行迴圈共享變數陷阱：`for (int i = 0; i < 10; i++)` 直接在 `Task.Run`／`Thread` 內讀取 `i`。
- 標準解法：`var temp = i;`（每次迭代獨立區域變數）以及 `foreach`（C# 5+ 每次迭代獨立變數的簡要對照）。
- 排程順序提醒：修正捕獲變數後，輸出集合元素齊全但順序仍由 `TaskScheduler` 排程決定，不可假設照 `0..9` 順序執行。

## 示範

1. 單執行緒 `List<Action>` 閉包捕獲對照（未複製 vs 複製區域變數）。
2. `for` 迴圈搭配 `Task.Run`（與 `Thread`）重現重複印出相同值，再以 `var temp = i;` 修正並觀察無固定順序但值不重複。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含解釋題判準、預測題（單執行緒固定輸出＋並行不變量判斷）與修改題（修正一段有捕獲陷阱的迴圈任務程式）。

## Acceptance criteria

- [x] 建立共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（使用明確 `Program` 與 `static void Main(string[] args)`），可建置且支援 `01`、`01-answer` 與預設入口。
- [x] 建立共用資源 `course/assets/`（`course.css`、`quiz.js`）與單元 01 的教材、HTML 短課程（`lessons/`）與速查頁（`reference/`），集中於 `course/01-captured-variables/`。
- [x] 明確區分「單執行緒閉包本質」與「並行迴圈陷阱」，並說明修正後不保證排程順序。
- [x] 包含解釋題判準、預測題（明確區分固定輸出與並發不變量）與可執行修改題參考解，三者與教材敘述一致。
- [x] 技術敘述查證 Microsoft Learn / C# 語言規格，記錄來源、適用版本與驗證日期於 `RESOURCES.md`。
- [x] 本機連結、錨點與執行指令檢查通過；本單元維持暫存教材，不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 01 在 `.scratch/20261218-concurrency-basics/` 內可用並通過最後驗收即可結案，不等待正式歸檔（由 [Ticket 07](07-publish-course.md) 追蹤）。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生作答、能力或個人學習進度。

## Answer

- **驗收日期**：2026-12-19
- **結案結果**：全數 6 項驗收條件通過，單元 01 於 `.scratch/20261218-concurrency-basics/` 結案（正式歸檔與知識庫索引更新留由 [Ticket 07](07-publish-course.md) 統一處理）。
- **主要產出**：
  - 共用 `net10.0` Console 專案：[ConcurrencyBasicsTutorial](../course/sample/ConcurrencyBasicsTutorial/README.md)（支援預設入口、`01`、`01-answer`）
  - 共用 HTML 資源：`course/assets/course.css`、`course/assets/quiz.js`
  - 單元 01 教材：[captured-variables.md](../course/01-captured-variables/captured-variables.md)、互動短課程 [0001-captured-variables.html](../course/01-captured-variables/lessons/0001-captured-variables.html)、速查頁 [captured-variables.html](../course/01-captured-variables/reference/captured-variables.html)、[RESOURCES.md](../course/01-captured-variables/RESOURCES.md)
- **驗證證據**：
  - **建置與程式執行（通過）**：.NET SDK `11.0.101` 建置 `net10.0` 專案 0 警告 0 錯誤；從 repo 根目錄與專案目錄實測預設入口、`01` 與 `01-answer`，單執行緒固定輸出（`5 5 5 5 5` vs `0 1 2 3 4`）與並行不變量（`0..9`／`Job #0..#5` 各一次、順序不固定）均與教材一致。
  - **互動邏輯與連結（通過）**：Node.js 驗證 `quiz.js` 正誤答、未作答與多種分隔字元輸入；7 份 HTML／Markdown 的本機連結與錨點檢查全數通過。
  - **範圍與索引（通過）**：本單元維持暫存教材，未加入根目錄 `README.md` 正式索引；教材與 `MISSION.md` 中「進行中／草稿」等過時標記已同步更新。
- **驗證限制**：本輪未以自動化瀏覽器執行截圖／視覺排版檢查；HTML 頁面結構、互動邏輯與連結已透過腳本驗證，並已實際上課使用。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`；尚未開始備課。
- 2026-12-19：認領並完成單元 01 備課（狀態維持 `claimed`，尚未執行最後驗收結案）。
  - 已建立共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（明確 `Program` 與 `static void Main(string[] args)`，含 `01`、`01-answer` 與預設入口）、共用 HTML 資源 `course/assets/`（`course.css`、`quiz.js`），以及單元 01 教材（`captured-variables.md`、`lessons/0001-captured-variables.html`、`reference/captured-variables.html`、`MISSION.md`、`NOTES.md`、`RESOURCES.md`）。
  - 程式建置與執行檢查（通過，SDK 11.0.101 / `net10.0`）：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`01` 與 `01-answer`，單執行緒固定輸出與並行不變量（`0..9`／`Job #0..#5` 各出現一次且順序不固定）均與教材一致。
  - 互動邏輯與連結檢查（通過）：Node.js 實測 `quiz.js` 正答、誤答、未作答與空白／逗號／頓號／換行分隔輸入；已檢查全部 7 份 HTML／Markdown 的本機連結與錨點無斷鏈；`teach/SKILL.md` 指紋已核對並記入 `NOTES.md`。
  - 未執行項目：本輪未在實際瀏覽器開啟 HTML 進行視覺排版與手動點擊檢查（待學生上課／最後驗收時確認）。本單元維持暫存教材，未加入根目錄 `README.md` 正式索引。
- 2026-12-19：依學生要求執行最後驗收，全數驗收條件通過，設為 `resolved` 並同步更新 [map.md](../map.md) 與教材過時狀態標記。
