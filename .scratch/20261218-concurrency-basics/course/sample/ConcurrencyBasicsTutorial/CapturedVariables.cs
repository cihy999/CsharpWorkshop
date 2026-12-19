namespace ConcurrencyBasicsTutorial
{
    internal static class CapturedVariables
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：單執行緒 List<Action> 閉包捕獲對照 ===");
            RunSingleThreadClosureDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：for 迴圈搭配 Task.Run（陷阱 vs 修正） ===");
            RunTaskCaptureDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：for 迴圈搭配 Thread（陷阱 vs 修正） ===");
            RunThreadCaptureDemo();
        }

        private static void RunSingleThreadClosureDemo()
        {
            // (A) 未複製區域變數：所有 Lambda 捕獲同一個迴圈變數 i
            List<Action> buggyActions = new List<Action>();
            for (int i = 0; i < 5; i++)
            {
                buggyActions.Add(() => Console.Write($"{i} "));
            }

            Console.Write("未複製（直接捕獲 i）：");
            foreach (Action action in buggyActions)
            {
                action();
            }
            Console.WriteLine();

            // (B) 複製到區域暫存變數：每次迭代產生獨立的 temp 變數
            List<Action> fixedActions = new List<Action>();
            for (int i = 0; i < 5; i++)
            {
                int temp = i;
                fixedActions.Add(() => Console.Write($"{temp} "));
            }

            Console.Write("修正版（var temp = i）：");
            foreach (Action action in fixedActions)
            {
                action();
            }
            Console.WriteLine();

            // (C) foreach 對照：C# 5 起每次迭代皆有獨立的迭代變數
            List<Action> foreachActions = new List<Action>();
            foreach (int n in new[] { 0, 1, 2, 3, 4 })
            {
                foreachActions.Add(() => Console.Write($"{n} "));
            }

            Console.Write("foreach 對照（C# 5+）：");
            foreach (Action action in foreachActions)
            {
                action();
            }
            Console.WriteLine();
        }

        private static void RunTaskCaptureDemo()
        {
            // (A) 陷阱：直接捕獲迴圈變數 i
            Task[] buggyTasks = new Task[10];
            Console.Write("Task.Run 陷阱（直接捕獲 i）：");
            for (int i = 0; i < 10; i++)
            {
                buggyTasks[i] = Task.Run(() => Console.Write($"{i} "));
            }
            Task.WaitAll(buggyTasks);
            Console.WriteLine();

            // (B) 修正：以區域暫存變數複製當前索引
            Task[] fixedTasks = new Task[10];
            Console.Write("Task.Run 修正（var temp = i）：");
            for (int i = 0; i < 10; i++)
            {
                int temp = i;
                fixedTasks[i] = Task.Run(() => Console.Write($"{temp} "));
            }
            Task.WaitAll(fixedTasks);
            Console.WriteLine();
            Console.WriteLine("（提示：修正版保證 0..9 恰好各出現一次，但輸出順序由 TaskScheduler 排程決定，每次執行可能不同。）");
        }

        private static void RunThreadCaptureDemo()
        {
            // (A) 陷阱：傳統 Thread 同樣會因捕獲共享變數 i 而印出重複值
            Thread[] buggyThreads = new Thread[10];
            Console.Write("Thread 陷阱（直接捕獲 i）：");
            for (int i = 0; i < 10; i++)
            {
                buggyThreads[i] = new Thread(() => Console.Write($"{i} "));
                buggyThreads[i].Start();
            }
            foreach (Thread thread in buggyThreads)
            {
                thread.Join();
            }
            Console.WriteLine();

            // (B) 修正：複製至區域暫存變數
            Thread[] fixedThreads = new Thread[10];
            Console.Write("Thread 修正（var temp = i）：");
            for (int i = 0; i < 10; i++)
            {
                int temp = i;
                fixedThreads[i] = new Thread(() => Console.Write($"{temp} "));
                fixedThreads[i].Start();
            }
            foreach (Thread thread in fixedThreads)
            {
                thread.Join();
            }
            Console.WriteLine();
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 01 修改練習參考解：派發 6 筆獨立工作 ===");

            const int jobCount = 6;
            Task[] tasks = new Task[jobCount];

            for (int i = 0; i < jobCount; i++)
            {
                // 修正重點：每次迭代建立獨立的區域暫存變數 jobId，讓 Lambda 捕獲它
                int jobId = i;
                tasks[i] = Task.Run(() =>
                {
                    Console.WriteLine($"Job #{jobId} 執行完成");
                });
            }

            // 等待所有任務完成後才輸出總結
            Task.WaitAll(tasks);
            Console.WriteLine($"全部 {jobCount} 筆工作皆已派發並完成（編號 0..{jobCount - 1} 各一次，順序不固定）。");
        }
    }
}
