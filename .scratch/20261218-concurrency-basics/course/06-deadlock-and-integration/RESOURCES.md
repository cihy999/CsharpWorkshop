# 單元 06：Deadlock 防範與並發整合實戰 Resources

## Knowledge

官方來源查證日期：2026-12-22；API 文件選用 `.NET 10`（`net10.0`），語言參考涵蓋 C# 13+ / `.NET 9+`（於 `.NET 10` 實測）與 Managed Threading 最佳實務。

- [Microsoft Learn：Managed Threading Best Practices](https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices)
  主要閱讀來源。確認 Deadlock 成因與核心防範策略：盡量減少同時持有多把鎖的需求、在必須多鎖時建立並嚴格遵守全域一致的加鎖順序（lock ordering）、善用逾時嘗試（如 `TryEnter`）避免無限阻塞，以及縮短臨界區範圍避免不必要的執行緒競爭。
- [Microsoft Learn：The `lock` statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
  確認 C# `lock` 陳述式明確禁止在主體內使用 `await` 表達式，並涵蓋傳統 `object`（`Monitor`）與 `.NET 9+` / `.NET 10` `System.Threading.Lock` 的使用指引。
- [Microsoft Learn：Async/Await Compiler Errors（含 `CS1996`）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/async-await-errors)
  確認編譯錯誤 **CS1996**（*Cannot await in the body of a lock statement*）：因同步鎖與特定實體執行緒綁定而 `await` 恢復可能切換執行緒，編譯器於編譯期即阻擋此用法；需要跨 `await` 互斥時應改用支援非同步等待的原語（如 `SemaphoreSlim`）。
- [Microsoft Learn：`System.Threading.Lock` Class（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock?view=net-10.0)
  確認 `.NET 9+` / `.NET 10` `System.Threading.Lock` 的執行緒親和性、`EnterScope()`、`TryEnter(TimeSpan)` 與 `Exit()` 使用規則，以及不可跨越 `await` 邊界持有鎖的限制。
- [課程來源素材摘要：Advanced C# multithreading with Task synchronization](../../references/summary-Advanced-CSharp-multithreading-with-Task-synchronization.md) 與 [Race Condition, critical section and lock 摘要](../../references/summary-Race-Condition-critical-section-and-lock-in-CSharp.md)
  提供本單元綜合案例（迴圈啟動多筆並行請求、一次性操作重複執行防護與鎖定慣例整合）的課程脈絡。

## Wisdom (Communities)

實務上多數 Deadlock 並不是「故意寫反」，而是系統長大後模組 A 呼叫模組 B、另一條路徑又從模組 B 回頭呼叫模組 A 造成的隱性循環。養成三個習慣能省下無數除錯時間：**第一，能不巢狀加鎖就別巢狀加鎖**；**第二，真的要鎖多個同類資源（如帳戶／錢包）時，永遠先依唯一 `Id` 排序再加鎖**；**第三，把鎖內縮到只剩記憶體狀態更新，絕不在鎖裡做 I/O、呼叫外部回呼或 `await`**。
