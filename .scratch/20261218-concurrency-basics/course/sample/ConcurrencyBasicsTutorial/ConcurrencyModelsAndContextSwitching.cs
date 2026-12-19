namespace ConcurrencyBasicsTutorial
{
    internal static class ConcurrencyModelsAndContextSwitching
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：查詢目前環境的邏輯處理器數與主執行緒 ID ===");
            int processorCount = Environment.ProcessorCount;
            int mainThreadId = Environment.CurrentManagedThreadId;
            Console.WriteLine($"邏輯處理器數（Environment.ProcessorCount）：{processorCount}");
            Console.WriteLine($"主執行緒 ID（Environment.CurrentManagedThreadId）：#{mainThreadId}");

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：啟動超過核心數的分段 Task.Run 工作，觀察交錯與執行緒切換 ===");
            RunInterleavingDemo(processorCount);

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：.NET 四大並行模型與情境分類對照 ===");
            PrintModelComparisonTable();
        }

        private static void RunInterleavingDemo(int processorCount)
        {
            // 刻意啟動超過邏輯處理器數的工作，觀察排程交錯與執行緒重複利用
            int workerCount = processorCount + 2;
            const int stepsPerWorker = 3;
            Task[] tasks = new Task[workerCount];
            int[] recordedThreadIds = new int[workerCount * stepsPerWorker];

            Console.WriteLine($"啟動 {workerCount} 個並行工作（大於本機 {processorCount} 顆邏輯處理器），每個工作分 {stepsPerWorker} 個步驟：");

            for (int i = 0; i < workerCount; i++)
            {
                // 承接單元 01：每次迭代建立獨立區域變數，避免閉包捕獲陷阱
                int workerId = i;
                tasks[i] = Task.Run(() =>
                {
                    for (int step = 1; step <= stepsPerWorker; step++)
                    {
                        int threadId = Environment.CurrentManagedThreadId;
                        // 每個 (workerId, step) 對應獨立陣列位置，彼此不共享寫入
                        recordedThreadIds[workerId * stepsPerWorker + (step - 1)] = threadId;

                        Console.WriteLine($"  Worker #{workerId:D2} | Step {step}/{stepsPerWorker} | Thread #{threadId:D2}");

                        // 模擬短暫運算並主動讓出時間片，讓交錯現象在開發機上更容易觀察
                        Thread.SpinWait(50_000);
                        Thread.Yield();
                    }
                });
            }

            Task.WaitAll(tasks);

            int distinctThreads = recordedThreadIds.Distinct().Count();
            Console.WriteLine($"完成統計：共 {workerCount} 個工作、{workerCount * stepsPerWorker} 筆步驟輸出，本次實際動用 {distinctThreads} 條 ThreadPool 執行緒。");
            Console.WriteLine("（必然成立：每個 Worker 皆完成 Step 1 -> 2 -> 3；非決定性：跨 Worker 交錯順序與分配到的 Thread ID 每次執行可能不同。）");
        }

        private static void PrintModelComparisonTable()
        {
            (string Model, string Workload, string Scenario, string Note)[] rows =
            {
                ("多執行緒（Multi-threading）", "一般並行／混合", "同時推進多項獨立背景工作", "現代 .NET 優先透過 ThreadPool，避免直接 new Thread"),
                ("平行處理（Parallel Processing）", "CPU 密集", "大量影像壓縮、矩陣與密碼學運算", "多執行緒子集，善用多顆核心達成真平行"),
                ("非同步程式設計（Async）", "I/O 密集", "等待資料庫查詢、HTTP API、檔案讀寫", "等待期間不佔執行緒（實作留待後續課程）"),
                ("響應式程式設計（Reactive）", "持續事件流", "即時股價推播、感測器或遊戲事件流", "以推播模型（如 IObservable<T> / Rx.NET）回應連續事件"),
                ("單執行緒（基準對照）", "輕量循序任務", "小型計算、單純讀設定檔", "無競態條件與死結風險，導入並行前先確認效益")
            };

            foreach (var row in rows)
            {
                Console.WriteLine($"- {row.Model}");
                Console.WriteLine($"  負載型態：{row.Workload} ｜ 典型情境：{row.Scenario}");
                Console.WriteLine($"  關鍵定位：{row.Note}");
            }
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 02 修改練習參考解：將工作拆為分段步驟以觀測交錯 ===");
            Console.WriteLine($"邏輯處理器數（Environment.ProcessorCount）：{Environment.ProcessorCount}");

            const int jobCount = 6;
            const int stepsPerJob = 3;
            Task[] tasks = new Task[jobCount];

            for (int i = 0; i < jobCount; i++)
            {
                // 保留單元 01 的區域暫存變數，避免閉包捕獲同一個 i
                int jobId = i;
                tasks[i] = Task.Run(() =>
                {
                    for (int step = 1; step <= stepsPerJob; step++)
                    {
                        int threadId = Environment.CurrentManagedThreadId;
                        Console.WriteLine($"Job #{jobId} | Step {step}/{stepsPerJob} | Thread #{threadId:D2}");

                        Thread.SpinWait(30_000);
                        Thread.Yield();
                    }
                });
            }

            Task.WaitAll(tasks);
            Console.WriteLine($"全部 {jobCount} 筆工作皆已完成 3 個步驟（共 {jobCount * stepsPerJob} 筆輸出；同一 Job 維持 1->2->3，跨 Job 交錯順序不固定）。");
        }
    }
}
