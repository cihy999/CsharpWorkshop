# 單元 02：四大並行模型與上下文切換 Resources

## Knowledge

官方來源查證日期：2026-12-19；API 文件選用 `.NET 10`（`net10.0`），概念指南涵蓋現代 .NET 並發與執行緒模型。

- [Microsoft Learn：Asynchronous programming scenarios（I/O-bound vs CPU-bound）](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/scenarios)
  主要閱讀來源。確認 I/O 密集（等待資料庫、網路、檔案，用 `async/await` 且不須 `Task.Run`）與 CPU 密集（昂貴運算，透過 `Task.Run` 或平行處理交給背景核心）的官方判準。
- [Microsoft Learn：The managed thread pool](https://learn.microsoft.com/en-us/dotnet/standard/threading/the-managed-thread-pool)
  確認現代 .NET 以受管理執行緒集區（ThreadPool）重複利用背景執行緒，減少頻繁建立與銷毀作業系統執行緒的成本。
- [Microsoft Learn：Parallel programming in .NET](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/)
  確認平行處理（Parallel Processing）著重於運用多顆處理器核心同時推進 CPU 密集運算。
- [Microsoft Learn：Using threads and threading](https://learn.microsoft.com/en-us/dotnet/standard/threading/using-threads-and-threading)
  確認作業系統以執行緒作為排程基本單位，以及執行緒上下文與多執行緒基礎概念。
- [Microsoft Learn：Managed threading best practices](https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices)
  確認過多執行緒競爭有限核心會增加上下文切換與競爭成本，導入多執行緒前應權衡實際效益與同步複雜度。
- [Microsoft Learn：Observer design pattern（`IObservable<T>` 與響應式推播）](https://learn.microsoft.com/en-us/dotnet/standard/events/observer-design-pattern)
  確認推播式（push-based）事件流與 `IObservable<T>`／Reactive Extensions（Rx.NET）的定位，並對照單次結果的 `Task<T>`。
- [Microsoft Learn：`Environment.ProcessorCount`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.environment.processorcount?view=net-10.0)
  確認取得目前行程可用邏輯處理器數量（考慮機器邏輯核心、CPU 親和性與容器／CPU 限制）的 API 行為。
- [Microsoft Learn：`Environment.CurrentManagedThreadId`（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.environment.currentmanagedthreadid?view=net-10.0)
  確認取得目前受管理執行緒唯一識別碼的高效能 API（對應分析規則 CA1840，優於 `Thread.CurrentThread.ManagedThreadId`）。
- [課程來源素材摘要：Master C# async/await with Concurrency（模組一）](../../references/summary-Master-CSharp-asyncawait-with-Concurrency-Like-a-Senior.md)
  本單元四大並行模型分類與 CPU／I/O 負載區分的脈絡來源。
- [課程來源素材摘要：Race Condition, critical section and lock（模組一、二）](../../references/summary-Race-Condition-critical-section-and-lock-in-CSharp.md)
  本單元有限核心、時間切片、上下文切換中斷流程與並行架構代價的脈絡來源。

## Wisdom (Communities)

導入並行本身是架構取捨（吞吐量／回應性 vs 同步複雜度、除錯成本與競爭開銷），實務上應以實際量測與瓶頸分析決定是否引入，不盲目「全改成多執行緒」。
