# Mission: 理解競態條件（Race Condition）成因並學會界定臨界區段（Critical Section）

## Why

依已確認的 [教材 spec](../../spec.md)，在開始學寫 `lock` 語法之前，必須先親眼看到「共享寫入＋上下文切換」如何把看似正常的程式碼（`count++` 與轉帳 `IsDone` 檢查）推向資料毀損與重複扣款。只有先學會盤點共享寫入狀態並劃準臨界區段邊界，下一課加鎖時才不會漏包檢查條件或誤鎖無關範圍。

## Success looks like

- 能區分共享資料的「純讀取（通常安全）」與「多執行緒寫入（會衝突）」，並拆解 `count++` 的「讀取 → 加一 → 寫回」三步驟如何造成遺失更新。
- 能推演來源教材 `Transaction.IsDone` 的 Check-Then-Act（檢查後修改）交錯時序，解釋為何最終 `IsDone == true` 卻仍發生重複轉帳。
- 能從一段多執行緒程式中正確盤點共享寫入狀態、劃定完整的臨界區段（Critical Section）邊界，並透過調整並行數與延遲參數穩定重現 Race Condition。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；單元 03 目前處於備課完成、待最後驗收階段，正式歸檔由 Ticket 07 統一處理。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 本單元刻意不提前教 `lock` 語法、`Monitor` 或 `.NET 9/10` `System.Threading.Lock`（留待單元 04、05）。
- 不展開 `Interlocked` 無鎖程式設計、`volatile` 與底層記憶體模型細節（留待後續課程或補充閱讀）。
