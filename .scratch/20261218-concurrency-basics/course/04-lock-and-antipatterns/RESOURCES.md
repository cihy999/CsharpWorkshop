# 單元 04：`lock` 與鎖定反模式 Resources

## Knowledge

官方來源查證日期：2026-12-19；API 文件選用 `.NET 10`（`net10.0`），語言參考涵蓋現代 C# / .NET 獨佔鎖定與安全指引。

- [Microsoft Learn：The `lock` statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
  主要閱讀來源。確認 `lock` 語法的獨佔鎖定語意、使用私有專用鎖定物件（`private readonly object`；並簡要預告 `.NET 9+` 專用 `System.Threading.Lock` 留待單元 05）以及避免鎖定 `this`、`Type`（`typeof`）與 `string` 實例的官方指引。
- [Microsoft Learn：Overview of Synchronization Primitives](https://learn.microsoft.com/en-us/dotnet/standard/threading/overview-of-synchronization-primitives)
  確認獨佔鎖定（`lock`／`Monitor`、`Mutex`、`SpinLock`）與非獨佔／並行數限制原語（`SemaphoreSlim`、`ReaderWriterLockSlim`）的分類與定位。
- [Microsoft Learn：Managed Threading Best Practices](https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices)
  確認實例資料與靜態資料的鎖定範圍原則，以及為何不可鎖定公開存取得到的物件參考（`this`、`Type`、字串）。
- [Microsoft Learn：`String.Intern(String)`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.string.intern?view=net-10.0)
  確認 CLR 字串留用池（String Intern Pool）機制：相同內容的字串常值會共用記憶體中的同一個參考（`object.ReferenceEquals` 回傳 `true`），說明為何 `lock ("literal")` 會造成跨類別意外撞鎖。
- [課程來源素材摘要：Race Condition, critical section and lock（模組四）](../../references/summary-Race-Condition-critical-section-and-lock-in-CSharp.md)
  本單元以 `lock` 修正 `Transaction.IsDone` 重複轉帳案例的脈絡來源。
- [課程來源素材摘要：Advanced C# multithreading with Task synchronization（模組一、二）](../../references/summary-Advanced-CSharp-multithreading-with-Task-synchronization.md)
  本單元獨佔鎖定與非獨佔鎖定分類、三大鎖定反模式（`this`、`typeof`、字串留用池）與私有 `readonly` 鎖物件最佳實踐的脈絡來源。

## Wisdom (Communities)

鎖定反模式最容易在「寫起來很順手」的時候埋下隱患：`lock (this)` 或 `lock ("my-lock")` 在單元測試裡通常不會立刻爆炸，等到日後被其他團隊呼叫或與第三方套件並存時，才會突然出現莫名其妙的效能卡頓或死結。養成「一律宣告 `private readonly object`／`private static readonly object`，絕不把鎖物件暴露出類別之外」的反射習慣，是寫出安全並行程式碼最划算的防線。
