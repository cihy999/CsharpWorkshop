# 單元 03：競態條件與臨界區段 Resources

## Knowledge

官方來源查證日期：2026-12-19；API 文件選用 `.NET 10`（`net10.0`），概念指南涵蓋現代 .NET 執行緒安全與資料同步基礎。

- [Microsoft Learn：Synchronizing Data for Multithreading](https://learn.microsoft.com/en-us/dotnet/standard/threading/synchronizing-data-for-multithreading)
  主要閱讀來源。確認 .NET 型別預設不具備執行緒安全、多執行緒存取共享資料時未同步會引發競態條件與狀態毀損，以及純讀取／不可變資料與寫入同步的差異。
- [Microsoft Learn：Overview of Synchronization Primitives](https://learn.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives)
  確認臨界區段（Critical Section）與互斥（Mutual Exclusion）的官方定義：對存取或更新共享資源的程式區段加以限制，使同一時間僅允許單一執行緒進入。
- [Microsoft Learn：Managed Threading Best Practices](https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices)
  確認競態條件（Race Condition）成因與實務建議：優先避免不必要的共享可變狀態，並妥善同步必須共享寫入的資料。
- [Microsoft Learn：`System.Threading.Interlocked`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked?view=net-10.0)
  確認多數電腦架構下一般遞增（如 `count++`）屬於非原子的 Read-Modify-Write（讀取 → 修改 → 寫回）操作，多執行緒同時執行會導致遺失更新（本單元僅引用其非原子性說明，`Interlocked` 本身列為補充閱讀）。
- [課程來源素材摘要：Race Condition, critical section and lock（模組二、三、四）](../../references/summary-Race-Condition-critical-section-and-lock-in-CSharp.md)
  本單元共享寫入衝突、`Transaction.IsDone` 重複轉帳案例與臨界區段界定的脈絡來源。

## Wisdom (Communities)

競態條件最棘手之處在於它具有非決定性：單機單人測試時可能完全沒重現，一上線遇到高並發就造成重複扣款或帳務短少。實務上不能靠「跑幾次沒出錯」判斷安全，必須養成靜態盤點「共享寫入狀態」與「Check-Then-Act 臨界區段邊界」的習慣。
