# Mission: 掌握 `lock` 底層 `Monitor` 機制與 `.NET 9 / .NET 10` `System.Threading.Lock` 新作法

## Why

依已確認的 [教材 spec](../../spec.md)，單元 04 已建立 `private readonly object` 與 `lock` 的安全使用原則。但只會寫 `lock` 語法，還不足以在遇到例外釋放疑問、反組譯除錯、或在新專案面臨 `.NET 9 / .NET 10` 新型別選擇時做出正確判斷。本單元揭開 `lock (object)` 底層展開為 `Monitor.Enter(locker, ref lockTaken)` 與 `try/finally` 的防洩漏設計，並完整介紹現代 `.NET 9+` / `.NET 10` 專屬的 `System.Threading.Lock`、`EnterScope()`、`TryEnter` 與 `CS9216` 警告陷阱。

## Success looks like

- 能寫出並說明傳統 `lock (object)` 編譯展開為 `Monitor.Enter(locker, ref lockTaken)` + `try/finally { if (lockTaken) Monitor.Exit(locker); }` 的流程，以及為何 C# 4+ 要將 `Enter` 放進 `try` 並以 `lockTaken` 避免鎖洩漏與 `SynchronizationLockException`。
- 能驗證臨界區內拋出例外時，無論手動 `Monitor` + `lockTaken`、傳統 `lock (object)` 或 `.NET 10` `using (_lock.EnterScope())`，都能安全釋放鎖讓後續執行緒繼續執行。
- 能在 `.NET 10` 專案中正確宣告 `private readonly Lock _lock = new();`，搭配 `lock (_lock)`、`using (_lock.EnterScope())`、`TryEnter` 與 `IsHeldByCurrentThread`，避開誤轉 `object` 觸發 `CS9216` 的陷阱，並說明新舊專案的選用考量。

## Constraints

- 教材與範例集中於暫存工作區 `.scratch/20261218-concurrency-basics/course/`；目前處於備課階段（待學生上課與最後驗收），正式歸檔由 Ticket 07 統一處理。
- 採「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」，題目後附預設收合解答。
- 只記錄教材設計與官方來源，不保存個人作答、能力或學習進度。

## Out of scope

- 不展開多鎖巢狀 Deadlock 重現與固定加鎖順序、以及不可在 `lock` 內 `await` 的深入實戰整合（留待單元 06）。
- 不深入 CLR SyncBlock／ThinLock 內部記憶體配置細節或 BenchmarkDotNet 效能基準測試（僅點出不需佔用物件標頭 SyncBlock 的概念差異）。
- 不展開 `Monitor.Wait` / `Monitor.Pulse` 條件變數通訊與 `SemaphoreSlim`（留待後續進階課程）。
