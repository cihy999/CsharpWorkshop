# Mission: 釐清 .NET 四大並行模型與上下文切換對流程的影響

## Why

依已確認的 [教材 spec](../../spec.md)，在進入 Race Condition（競態條件）與 `lock` 之前，必須先建立正確的並行架構地圖：分辨多執行緒、平行處理、非同步與響應式四種模型的適用場景，並理解「CPU 核心有限 → 時間切片 → 上下文切換」如何把原本連續的流程在中途打斷，以及為何不該盲目把所有程式都改成多執行緒。

## Success looks like

- 能辨別多執行緒、平行處理、非同步與響應式四種並行模型的定位，並以「CPU 密集 vs I/O 密集」判準為常見情境選對模型。
- 能解釋有限邏輯處理器數、時間切片與上下文切換如何造成「某個工作尚未做完就被切走」，並區分必然成立的步驟不變量與非決定性排程輸出。
- 能將一段單段執行的 `Task.Run` 程式改寫為可觀測步驟交錯與 `Environment.CurrentManagedThreadId` 的分段程式，並說出導入並行的架構代價。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；單元 02 已完成驗收結案，正式歸檔由 Ticket 07 統一處理。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 本單元對非同步程式設計只做概念定位，不提前展開 `async/await` 編譯器狀態機、`SynchronizationContext`、`CancellationToken` 或 `ValueTask`（留待後續課程）。
- 不提前展開 Race Condition 重現與 `lock` 實作（留待單元 03、04）。
