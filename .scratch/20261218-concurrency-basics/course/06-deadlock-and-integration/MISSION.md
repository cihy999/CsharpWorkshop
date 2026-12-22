# Mission: 避開臨界區卡頓與 Deadlock，並獨立完成並發綜合實戰修補

## Why

依已確認的 [教材 spec](../../spec.md)，單元 01～05 已逐步建立閉包捕獲變數、並行模型與上下文切換、Race Condition 與臨界區段、`lock` 反模式、`Monitor` + `lockTaken` 以及 `.NET 9 / .NET 10` `System.Threading.Lock`。本單元作為最後一個主線單元，補齊實務撰寫鎖定程式碼時最關鍵的三道防線——縮短臨界區避免排隊卡頓、識別雙鎖 Deadlock 並以固定加鎖順序化解、理解 `lock` 內不可 `await`（`CS1996`）的邊界——再透過綜合案例將整門課的技能串聯落地。

## Success looks like

- 能辨識臨界區過長導致並行退化為串行排隊的問題，並將無關共享狀態的耗時準備／I/O 移出鎖外。
- 能解釋雙鎖相反順序造成的 Deadlock 成因，透過 `TryEnter` 逾時安全觀測互等，並以「全域一致的加鎖順序（如依 `Id` 排序）」從根源消除死結。
- 能說明 `lock`（含 `Monitor` 與 `System.Threading.Lock`）因執行緒親和性而禁止在區塊內 `await`（編譯錯誤 `CS1996`），以及移出鎖外或改用 `SemaphoreSlim`（後續課程）的處理方向。
- 能在綜合案例中一次修補迴圈閉包捕獲、Race Condition、鎖物件反模式、短臨界區與固定加鎖順序，並驗證所有不變量通過。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；本單元目前為備課完成待驗收狀態，尚未結案，正式歸檔由 Ticket 07 統一處理。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 不深入 `SemaphoreSlim` 實作細節、`async/await` 狀態機、`CancellationToken`、`ReaderWriterLockSlim` 或 `System.Threading.Channels`（僅作明確預告，留待後續進階課程）。
- 不建立正式效能基準（BenchmarkDotNet）或涵蓋跨分散式系統的分散式鎖。
- 不在本單元執行正式歸檔或修改根目錄 `README.md` 索引。
