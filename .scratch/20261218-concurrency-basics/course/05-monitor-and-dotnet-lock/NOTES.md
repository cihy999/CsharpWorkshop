# 教材設計備註（單元 05）

- 本目錄為單元 05 的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄；樣式與互動腳本復用 `../assets/`；共用 C# 示範專案位於 `../sample/ConcurrencyBasicsTutorial/`。
- `teach` 相容性核對（2026-12-22）：沿用單元 01～04 已核對之 `teach/SKILL.md` 現行版本（SHA-256 `daddaa2b6bfad40135e2b422be1b9a6e8b240552d39177264c56ead9b3284add`，教學原則與本專案邊界相容）及 `MISSION-FORMAT.md`／`RESOURCES-FORMAT.md`。
- 專案規範優先：不建立 `learning-records`，不保存個人作答或能力紀錄；瀏覽器測驗僅於本頁即時顯示回饋。
- 教學編排重點：
  1. 先由「`lock (object)` 其實是語法糖」切入，完整列出 C# 4+ 編譯展開的 `Monitor.Enter(locker, ref lockTaken)` + `try/finally { if (lockTaken) Monitor.Exit(locker); }`，對照舊版將 `Enter` 放在 `try` 外的鎖洩漏風險，並以實作對照臨界區拋例外後仍正常釋放鎖。
  2. 接著介紹 `.NET 9 / .NET 10`（C# 13+）專用的 `System.Threading.Lock`：宣告 `private readonly Lock _lock = new();`、編譯器展開為 `using (_lock.EnterScope())`（底層 `Lock.Scope` `ref struct` 的 `Dispose()`）、型別安全與不需佔用物件標頭 SyncBlock 的優勢，以及 `TryEnter`、`IsHeldByCurrentThread` 實測。
  3. 明確拆解誤將 `Lock` 轉型成 `object` 再 `lock ((object)_lock)` 導致的 `CS9216` 編譯器警告與「退回 `Monitor` 導致鎖到不同鎖機制」的危險陷阱；為保持共用專案 `0 警告、0 錯誤`，反例僅列於教材與示範提醒文字中，不在可建置專案內刻意觸發警告。
  4. 互動測驗沿用 `../assets/quiz.js`：3 題單選題選項字數相近並輪換答案位置（`b`、`c`、`a`）；1 題編譯展開與 `CS9216` 診斷填空題透過 `textarea`（`data-expected="M L L W"`）檢核 `Monitor`、`System.Threading.Lock` 與 `CS9216` 辨識。
- 尚未製作的後續單元（單元 06）暫不建立空連結。
