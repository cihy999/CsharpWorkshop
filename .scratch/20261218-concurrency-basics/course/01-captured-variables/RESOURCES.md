# 單元 01：捕獲變數與並行迴圈陷阱 Resources

## Knowledge

官方來源查證日期：2026-12-19；API 文件選用 `.NET 10`（`net10.0`），語言規格涵蓋 `C# 5+` 至現代 C#。

- [Microsoft Learn：Lambda expressions and anonymous functions — Capture of outer variables](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions#capture-of-outer-variables-and-variable-scope-in-lambda-expressions)
  主要閱讀來源。確認 Lambda 捕獲的是外部變數本身而非值副本、被捕獲變數的生命週期會延長至委派可被 GC 為止，以及 `static` Lambda（C# 9+）防止意外捕獲的語法。
- [Microsoft Learn：Iteration statements（`for` 與 `foreach`）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements)
  確認 `for` 與 `foreach` 迴圈語意與變數範圍。
- [Microsoft Learn：C# Language Specification — The `foreach` statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/statements#1395-the-foreach-statement)
  確認 C# 5 起語言規格將 `foreach` 迭代變數視為每次迭代獨立的區域變數實例（與 `for` 共用單一計數變數不同）。
- [Microsoft Learn：`Task.Run`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.run?view=net-10.0)
  確認 `Task.Run` 將工作排入預設 ThreadPool 並回傳代表該工作的 `Task`。
- [Microsoft Learn：`Task.WaitAll`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitall?view=net-10.0)
  確認 `Task.WaitAll` 會封鎖目前執行緒直到所有指定 `Task` 完成。
- [Microsoft Learn：`TaskScheduler`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler?view=net-10.0)
  確認任務由排程器分派至底層執行緒，不保證並行任務依建立順序執行。
- [Microsoft Learn：`Thread` 類別（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.thread?view=net-10.0)
  確認 `Thread` 建構、`Start()` 與 `Join()` 的最小必要用法，用於對照 `Task.Run` 同樣會踩閉包捕獲陷阱。
- [課程來源素材摘要：Captured Variables](../../references/summary-The-how-to-of-Concurrency-in-CSharp-Episode-1-Captured-Variables.md)
  本單元核心範例脈絡來源（單執行緒閉包 → `Task.Run` / `Thread` 陷阱 → `var temp = i;` 解法 → `TaskScheduler` 排程不保證順序）。

## Wisdom (Communities)

本單元聚焦 C# 語言規格的閉包語意與標準修正寫法，無須交由社群權衡的架構取捨。
