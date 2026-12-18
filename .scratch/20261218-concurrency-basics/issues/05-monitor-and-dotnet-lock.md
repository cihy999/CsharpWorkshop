# 05: `lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？

Status: ready-for-agent
Category: enhancement

**What to build:** 完成單元 05 的教材、示範、互動短課程與速查頁，揭開傳統 `lock (object)` 展開為 `Monitor.Enter(locker, ref lockTaken)` 與 `try/finally` 的安全機制，並完整介紹 `.NET 9 / .NET 10` 新型別 `System.Threading.Lock` 與 `EnterScope()` 的現代寫法與差異。

Blocked by: 04

**相依課程 Ticket：** [04](04-lock-and-antipatterns.md)

## 目標

能說明 `lock (object)` 與 `Monitor.Enter(..., ref lockTaken)` / `Monitor.Exit` 的對應關係與例外防洩漏原理，並能在 `.NET 10` 專案中正確使用 `System.Threading.Lock`（含 `lock (_lock)` 與 `using (_lock.EnterScope())`）及說明選用考量。

## 先備知識

單元 04 的 `lock` 語法與私有 `object` 鎖定慣例。

## 講解範圍

- `lock (object)` 的編譯展開：`bool lockTaken = false; try { Monitor.Enter(locker, ref lockTaken); ... } finally { if (lockTaken) Monitor.Exit(locker); }`。
- 為何演進為 `ref bool lockTaken`（C# 4+）：舊版把 `Monitor.Enter` 寫在 `try` 之外若發生非預期例外可能鎖洩漏；放入 `try` 並以 `lockTaken` 判斷才安全釋放。
- 臨界區內拋出例外時，`lock` 仍能正確釋放鎖讓後續執行緒繼續，不致永久卡死。
- **`.NET 9 / .NET 10` 新作法：`System.Threading.Lock`**（C# 13+ / `.NET 9+` 編譯器支援，於 `.NET 10` 實測）：
  - 宣告 `private readonly Lock _lock = new();`（取代 `object`）。
  - 編譯器偵測到目標型別為 `System.Threading.Lock` 時，`lock (_lock)` 不再走 `Monitor`，而是展開為 `using (_lock.EnterScope())`（底層為 `Lock.Scope` `ref struct` 的 `Dispose()` 釋放）。
  - 型別安全與效能優勢（避免誤鎖任意 `object`、不需佔用物件標頭 SyncBlock），以及 `TryEnter` / `IsHeldByCurrentThread` 等實用成員簡要介紹。
  - 注意陷阱：若將 `Lock` 實例轉型成 `object` 再 `lock ((object)_lock)` 會退回 `Monitor` 且鎖到不同鎖機制（編譯器警告 CS9216）。
- 實務選用建議：新專案（`.NET 9+` / `.NET 10`）優先用 `System.Threading.Lock`；需相容舊框架或維護既有程式碼時理解並沿用 `object` + `Monitor`。

## 示範

1. 例外釋放鎖示範：臨界區內模擬拋例外，對照手動 `Monitor.Enter(..., ref lockTaken)` + `try/finally` 與 `lock (object)` 都能正常讓下一條執行緒進入。
2. `.NET 10` `System.Threading.Lock` 示範：以 `private readonly Lock _lock = new();` 搭配 `lock (_lock)` 與 `using (_lock.EnterScope())` 保護共享狀態，並示範 `TryEnter` 的逾時／非阻塞嘗試。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含 `lockTaken` 必要性與 `object` vs `Lock` 差異解釋題、例外釋放行為預測題，以及將一段傳統 `object` 鎖改寫為 `.NET 10` `System.Threading.Lock`（或 `EnterScope()`）的修改練習。

## Acceptance criteria

- [ ] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `05` 與 `05-answer`，在 `net10.0` 下可建置（0 警告、0 錯誤）並實際驗證。
- [ ] 單元 05 教材、HTML 短課程與速查頁集中於 `course/05-monitor-and-dotnet-lock/`，沿用 `course/assets/`。
- [ ] 清楚對照傳統 `Monitor.Enter(..., ref lockTaken)` 與 `.NET 9 / .NET 10` `System.Threading.Lock`（含 `EnterScope()` 與誤轉 `object` 警告 CS9216）。
- [ ] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [ ] 技術敘述查證 Microsoft Learn 官方文件（含 C# `lock` 陳述式與 `System.Threading.Lock` API 文件），更新 `RESOURCES.md` 並明確標註 `.NET 9+` / `.NET 10`。
- [ ] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 05 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
