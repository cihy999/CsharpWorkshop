# Mission: 正確使用 `lock` 保護臨界區段並避開鎖定物件三大反模式

## Why

依已確認的 [教材 spec](../../spec.md)，單元 03 已經透過計數器與轉帳 `IsDone` 案例重現競態條件並劃定臨界區段。本單元要將「劃定邊界」轉化為「安全互斥實作」：學會用私有的 `readonly object` 搭配 `lock` 恢復資料一致性、依狀態範圍正確選擇實例鎖或靜態鎖，並徹底理解 `lock(this)`、`lock(typeof(...))` 與 `lock("string")` 為何會把鎖暴露給外部或引發跨模組衝突。

## Success looks like

- 能用 `private readonly object` 搭配 `lock` 保護完整臨界區段（涵蓋 Check-Then-Act 的檢查、動作與旗標寫回），驗證多次並行執行下轉帳只發生一次、共享計數器精準無遺失更新。
- 能依受保護狀態的生命週期，正確區分實例鎖（`private readonly object`）與靜態鎖（`private static readonly object`），並能解釋為何必須加上 `readonly`。
- 能診斷並改寫 `lock(this)`、`lock(typeof(...))` 與 `lock("string")` 三大反模式，並說明其共同成因（鎖物件暴露／字串留用池共用參考）。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；單元 04 目前為備課完成（待驗收），正式歸檔由 Ticket 07 統一處理。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 不深入 `lock` 反組譯後的 `Monitor.Enter(locker, ref lockTaken)`、`try/finally` 鎖洩漏演進，以及 `.NET 9 / .NET 10` `System.Threading.Lock` 實作細節（留待單元 05）。
- 不展開雙鎖巢狀 Deadlock 重現與固定加鎖順序、以及非獨佔鎖（`SemaphoreSlim`、`ReaderWriterLockSlim`）的實作細節（留待單元 06 與後續課程）。
