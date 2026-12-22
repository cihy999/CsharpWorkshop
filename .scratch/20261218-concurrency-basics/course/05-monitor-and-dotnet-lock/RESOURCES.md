# 單元 05：`Monitor` 與 `.NET 9 / .NET 10` `System.Threading.Lock` Resources

## Knowledge

官方來源查證日期：2026-12-22；API 文件選用 `.NET 10`（`net10.0`），語言參考涵蓋 C# 13+ / `.NET 9+`（於 `.NET 10` 實測）與傳統 `Monitor` 展開機制。

- [Microsoft Learn：The `lock` statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
  主要閱讀來源。確認 `lock (x)` 依目標型別的兩種編譯展開：當目標為 `System.Threading.Lock`（C# 13+ / `.NET 9+`）時展開為 `using (x.EnterScope())`；當目標為傳統參考型別（如 `object`）時展開為 `Monitor.Enter(__lockObj, ref __lockWasTaken)` 搭配 `try/finally` 與 `if (__lockWasTaken) Monitor.Exit(__lockObj)`，以及官方建議在 `.NET 9+` 優先採用 `System.Threading.Lock`。
- [Microsoft Learn：`System.Threading.Lock` Class（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock?view=net-10.0)
  確認 `.NET 9+` 引入、於 `.NET 10` 支援的專用鎖型別設計，包含 `EnterScope()`（回傳 `Lock.Scope` `ref struct`）、`Enter()`、`Exit()`、`TryEnter()`（無參數／`int`／`TimeSpan` 多載）與 `IsHeldByCurrentThread` 屬性，以及不可跨越 `await` 邊界持有鎖的注意事項。
- [Microsoft Learn：`Monitor.Enter(Object, Boolean)` Method（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.monitor.enter?view=net-10.0)
  確認 `ref bool lockTaken` 參數設計目的：在 `try` 區塊內以原子方式回報鎖是否成功取得，即使取得期間發生非預期例外也能正確判斷是否該於 `finally` 呼叫 `Monitor.Exit`，同時避免鎖洩漏與未持有卻呼叫 `Exit` 觸發 `SynchronizationLockException`。
- [Microsoft Learn：Lock statement errors and warnings（CS9216）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/lock-semantics)
  確認 C# 13+ 編譯器警告 **CS9216**：將 `System.Threading.Lock` 值轉換為其他型別（如 `object`）後傳入 `lock` 陳述式時，編譯器會改採傳統 `Monitor` 鎖定機制而非 `Lock.EnterScope()`，造成非預期行為甚至與同一物件上的 `Lock` 呼叫互不互斥。
- [課程來源素材摘要：Advanced C# multithreading with Task synchronization（模組三、四）](../../references/summary-Advanced-CSharp-multithreading-with-Task-synchronization.md)
  本單元反組譯揭露 `lock` 展開為 `Monitor.Enter` / `Monitor.Exit`、舊版 `Enter` 在 `try` 外的鎖洩漏風險，以及 C# 4+ `ref bool lockTaken` 演進的脈絡來源。

## Wisdom (Communities)

理解 `lock` 底層並不是為了要大家到處改寫成冗長的手動 `Monitor.Enter`——日常同步仍優先寫最簡潔的 `lock (_lock)`。真正學底層的價值在於：第一，知道例外不會把鎖留在半空中；第二，知道何時需要跳出 `lock` 改用 `TryEnter(timeout)` 避免無限等待；第三，在升級到 `.NET 9 / .NET 10` 時能安心採用 `System.Threading.Lock`，並且一眼看出 `object _locker = new Lock();` 這種會觸發 `CS9216` 的地雷寫法。
