# 02: 四種「並行」差在哪？上下文切換為什麼會打斷流程？

Status: claimed
Category: enhancement

**What to build:** 完成單元 02 的教材、示範、互動短課程與速查頁，建立 .NET 四大並行模型地圖（CPU 密集 vs I/O 密集），並說明有限 CPU 核心、時間切片、上下文切換與導入並行的架構代價。

Blocked by: 01

**相依課程 Ticket：** [01](01-captured-variables.md)

## 目標

能辨別多執行緒、平行處理、非同步與響應式四種並行模型的適用場景，並能解釋時間切片與上下文切換如何中斷執行流程、以及為何不應盲目導入多執行緒。

## 先備知識

單元 01 的 `Task.Run`、`Task.WaitAll` 與最小多執行緒執行經驗。

## 講解範圍

- 並行（Concurrency）的總覽定義與四大類型辨析：
  - 多執行緒（Multi-threading，現代以 ThreadPool 為主）
  - 平行處理（Parallel Processing，多核心真平行、CPU 密集）
  - 非同步程式設計（Asynchronous Programming，I/O 密集、不佔執行緒，此處僅概念定位，實作留給方案 B）
  - 響應式程式設計（Reactive Programming，持續事件流）
- CPU 密集 vs I/O 密集的初步判準。
- 實體核心數限制、時間切片（Time Slicing）與上下文切換（Context Switching）如何造成「任務尚未做完就被切走」。
- 導入並行的成本與取捨：單執行緒不會有競態與死結，引入並行前須先確認實際效益。

## 示範

1. 查詢目前環境的邏輯處理器數（`Environment.ProcessorCount`），並啟動超過核心數的多個 `Task.Run` 工作，印出 `Environment.CurrentManagedThreadId` 與分段步驟，觀察交錯執行與執行緒切換現象。
2. 透過情境分類表對照四種並行模型（例如大量影像壓縮、等待資料庫查詢、即時股價／遊戲事件流等）。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含模型情境判別解釋題、交錯行為預測題，以及將一段示範調整為可觀測步驟交錯的小修改練習。

## Acceptance criteria

- [ ] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `02` 與 `02-answer`，可建置並實際執行。
- [ ] 單元 02 教材、HTML 短課程與速查頁集中於 `course/02-concurrency-models-and-context-switching/`，沿用 `course/assets/`。
- [ ] 清楚區分四大並行模型與 CPU／I/O 負載，不提前陷入 `async/await` 狀態機細節。
- [ ] 包含解釋題判準、預測題與可執行修改題參考解，並明確區分必然不變量與非決定性排程輸出。
- [ ] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [ ] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 02 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
- 2026-12-19：認領並完成單元 02 備課（狀態維持 `claimed`，尚未執行最後驗收結案）。
  - 已擴充共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（新增 `ConcurrencyModelsAndContextSwitching.cs`，更新 `Program.cs` 與 `README.md` 支援 `02` 與 `02-answer`），並於 `course/02-concurrency-models-and-context-switching/` 建立單元 02 教材（`concurrency-models-and-context-switching.md`、`lessons/0001-concurrency-models-and-context-switching.html`、`reference/concurrency-models-and-context-switching.html`、`MISSION.md`、`NOTES.md`、`RESOURCES.md`），沿用 `course/assets/`。
  - **建置與程式執行檢查（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`02` 與 `02-answer`。實測本機 32 邏輯處理器啟動 34 個分段工作（102 筆步驟輸出，動用 20 條 ThreadPool 執行緒）及 6 筆參考解工作（18 筆步驟輸出），皆可清楚觀察跨工作交錯與必然不變量（單一工作內必為 `Step 1 -> 2 -> 3`）。
  - **互動邏輯與本機連結檢查（通過）**：Node.js 驗證 `lessons/0001-concurrency-models-and-context-switching.html` 全數 4 組測驗表單（3 組單選正誤／未作答＋1 組 `P A R S` 情境分類填空，含空白／逗號／頓號／換行與大小寫容錯）；檢查 7 份 HTML／Markdown 共 24 處本機連結與錨點全數有效。
  - **未執行項目**：本輪未在實際瀏覽器開啟 HTML 進行視覺排版與手動點擊檢查（待學生上課／最後驗收時確認）。本單元維持暫存教材，未加入根目錄 `README.md` 正式索引。
