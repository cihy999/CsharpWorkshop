# 03: 為什麼多條執行緒同時改同一筆資料會出錯？

Status: ready-for-agent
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

- [ ] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `03` 與 `03-answer`，可建置並穩定觀察到 Race Condition 現象。
- [ ] 單元 03 教材、HTML 短課程與速查頁集中於 `course/03-race-condition-and-critical-section/`，沿用 `course/assets/`。
- [ ] 完整保留來源教材轉帳 `IsDone` 案例脈絡，並清楚交代純讀取 vs 共享寫入與臨界區段邊界。
- [ ] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [ ] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [ ] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 03 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
