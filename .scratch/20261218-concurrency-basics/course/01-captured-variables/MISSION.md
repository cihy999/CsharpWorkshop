# Mission: 釐清 Lambda 閉包捕獲變數與並行迴圈陷阱

## Why

依已確認的 [教材 spec](../../spec.md)，本課程最終目標是讓讀者能辨識並發程式中的常見地雷並正確保護共享狀態。在進入多執行緒模型與 `lock` 之前，本單元先解決最常在寫第一個並行迴圈時踩到的坑：為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值。

## Success looks like

- 能解釋 Lambda 閉包捕獲的是「外部變數本身」而非建立當下的值，並用單執行緒範例證明這不是多執行緒專屬問題。
- 能預測單執行緒延遲呼叫的固定輸出，並能區分並行修正後的「必然不變量（值不重複且齊全）」與「非決定性排程順序」。
- 能以區域暫存變數（`var temp = i;`）修正有捕獲陷阱的 `for` 迴圈任務程式並執行驗證。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；單元 01 備課期間 Ticket 01 維持 `claimed`。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 本單元不展開 TPL 內部排程、`Task.Factory.StartNew` 選項、`ValueTask`、`async/await`、執行緒池演算法或 `lock`／Race Condition（留待後續單元）。
