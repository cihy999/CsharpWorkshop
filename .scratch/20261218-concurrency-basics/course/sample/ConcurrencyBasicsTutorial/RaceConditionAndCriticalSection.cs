namespace ConcurrencyBasicsTutorial
{
    internal static class RaceConditionAndCriticalSection
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：共享狀態對照——純讀取（安全） vs 共享寫入 count++（遺失更新） ===");
            RunReadOnlyVsSharedCounterDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：轉帳重複扣款重現（Transaction.IsDone Check-Then-Act） ===");
            RunUnsafeTransferDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：盤點共享狀態與界定臨界區段（Critical Section） ===");
            PrintCriticalSectionChecklist();
        }

        private static void RunReadOnlyVsSharedCounterDemo()
        {
            // 純讀取的共享常數／只讀資料：沒有任何執行緒會改寫它
            const int workerCount = 4;
            const int incrementsPerWorker = 100_000;
            const int expectedTotal = workerCount * incrementsPerWorker;

            // 共享可寫入狀態：4 條執行緒同時對同一個變數執行 count++
            int sharedCount = 0;
            int[] readOnlyChecks = new int[workerCount];
            Task[] tasks = new Task[workerCount];

            for (int i = 0; i < workerCount; i++)
            {
                int workerId = i; // 承接單元 01：建立獨立區域變數
                tasks[i] = Task.Run(() =>
                {
                    // 純讀取共享常數 incrementsPerWorker：每條執行緒都讀到一致的值
                    readOnlyChecks[workerId] = incrementsPerWorker;

                    // 共享寫入：count++ 看似單行，實際上是「讀取 → 加一 → 寫回」三步驟
                    for (int step = 0; step < incrementsPerWorker; step++)
                    {
                        sharedCount++;
                    }
                });
            }

            Task.WaitAll(tasks);

            bool allReadOnlyConsistent = readOnlyChecks.All(v => v == incrementsPerWorker);
            Console.WriteLine($"純讀取檢查（4 條任務讀取共享常數 {incrementsPerWorker:N0}）：全部一致 = {allReadOnlyConsistent}");
            Console.WriteLine($"共享寫入計數器（4 條任務各累加 {incrementsPerWorker:N0} 次）：");
            Console.WriteLine($"  預期總數：{expectedTotal:N0}");
            Console.WriteLine($"  實際結果：{sharedCount:N0}");
            Console.WriteLine($"  遺失更新：{expectedTotal - sharedCount:N0} 次");
            Console.WriteLine("（必然成立：實際結果 <= 預期總數；非決定性：每次遺失的次數由上下文切換與核心交錯時機決定。）");
        }

        private static void RunUnsafeTransferDemo()
        {
            const int clickCount = 3;
            UnsafeTransaction transaction = new UnsafeTransaction(transferAmount: 1_000, processingDelayMs: 50, maxRequests: clickCount);
            Task[] tasks = new Task[clickCount];

            Console.WriteLine($"模擬使用者連續快速點擊 {clickCount} 次轉帳（單筆金額 NT${transaction.TransferAmount:N0}，未加鎖）：");

            for (int i = 0; i < clickCount; i++)
            {
                int requestId = i + 1;
                tasks[i] = Task.Run(() => transaction.Transfer(requestId));
            }

            Task.WaitAll(tasks);

            int actualTransfers = transaction.ActualTransferCount;
            Console.WriteLine($"統計結果：預期轉帳 1 次（NT${transaction.TransferAmount:N0}），實際轉帳 {actualTransfers} 次（共 NT${actualTransfers * transaction.TransferAmount:N0}），最終 IsDone = {transaction.IsDone}。");
            Console.WriteLine("（雖然最終 IsDone 為 True，但多條執行緒在設為 True 前已同時通過 if (!IsDone) 檢查，造成重複扣款！）");
        }

        private static void PrintCriticalSectionChecklist()
        {
            Console.WriteLine("盤點 UnsafeTransaction 內的狀態與邊界：");
            Console.WriteLine("- 純讀取狀態（安全）：TransferAmount（唯讀設定，沒有任何執行緒修改）");
            Console.WriteLine("- 共享寫入狀態（需保護）：IsDone（以及任何由多執行緒共用寫入的餘額／狀態欄位）");
            Console.WriteLine("- 臨界區段（Critical Section）邊界：");
            Console.WriteLine("    [起點] 檢查 if (!IsDone)");
            Console.WriteLine("    [內部] 執行轉帳處理");
            Console.WriteLine("    [終點] 設為 IsDone = true");
            Console.WriteLine("  提醒：若只保護 IsDone = true 而沒把「檢查」包進來，仍會發生 Check-Then-Act 重複進入。");
            Console.WriteLine("  （如何用 lock 實作互斥保護，將於單元 04 進行。）");
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 03 修改練習參考解：調整參數重現 Check-Then-Act 競態條件並標示臨界區段 ===");

            // 修改參數：將單次請求改為 4 條並行請求，並加入 50ms 模擬處理延遲，揭露原本被隱藏的 Race Condition
            const int clickCount = 4;
            const int processingDelayMs = 50;

            UnsafeTransaction transaction = new UnsafeTransaction(transferAmount: 500, processingDelayMs: processingDelayMs, maxRequests: clickCount);
            Task[] tasks = new Task[clickCount];

            Console.WriteLine($"實驗參數：並行請求數 = {clickCount}、模擬處理延遲 = {processingDelayMs} ms、唯讀單筆金額 = NT${transaction.TransferAmount:N0}");

            for (int i = 0; i < clickCount; i++)
            {
                int requestId = i + 1;
                tasks[i] = Task.Run(() => transaction.TransferWithTrace(requestId));
            }

            Task.WaitAll(tasks);

            int actualTransfers = transaction.ActualTransferCount;
            Console.WriteLine();
            Console.WriteLine($"實測結果：預期轉帳 1 次（NT${transaction.TransferAmount:N0}），實際轉帳 {actualTransfers} 次（共 NT${actualTransfers * transaction.TransferAmount:N0}），最終 IsDone = {transaction.IsDone}。");
            Console.WriteLine("共享狀態盤點：TransferAmount 為純讀取（安全）；IsDone 為共享寫入（需受臨界區段保護）。");
            Console.WriteLine("臨界區段邊界：必須完整涵蓋「if (!IsDone) 檢查 → 執行轉帳 → IsDone = true」。");
        }

        private sealed class UnsafeTransaction
        {
            private readonly int _processingDelayMs;
            // 每個請求只寫入自己的陣列索引，用來正確觀測到底有幾筆請求真正執行了轉帳
            private readonly bool[] _executedByRequest;

            // 純讀取（建立後不再修改）：多條執行緒同時讀取不會發生寫入衝突
            public int TransferAmount { get; }

            // 共享可寫入狀態：多條執行緒同時讀寫且未同步，會引發 Race Condition
            public bool IsDone { get; private set; }
            public int ActualTransferCount => _executedByRequest.Count(executed => executed);

            public UnsafeTransaction(int transferAmount, int processingDelayMs, int maxRequests)
            {
                TransferAmount = transferAmount;
                _processingDelayMs = processingDelayMs;
                _executedByRequest = new bool[maxRequests];
            }

            public void Transfer(int requestId)
            {
                int tid = Environment.CurrentManagedThreadId;

                // --- Critical Section Start（此區段應不可交錯，單元 04 將以 lock 保護）---
                if (!IsDone)
                {
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 讀到 IsDone == false，開始處理轉帳...");

                    // 模擬轉帳處理耗時（放大上下文切換與交錯視窗，穩定重現 Check-Then-Act 問題）
                    if (_processingDelayMs > 0)
                    {
                        Thread.Sleep(_processingDelayMs);
                    }

                    _executedByRequest[requestId - 1] = true;
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 完成轉帳 NT${TransferAmount:N0}！");
                    IsDone = true;
                }
                else
                {
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 讀到 IsDone == true，略過重複轉帳。");
                }
                // --- Critical Section End ---
            }

            public void TransferWithTrace(int requestId)
            {
                int tid = Environment.CurrentManagedThreadId;
                // 純讀取共享設定：每條執行緒讀到的值皆一致
                int amountSnapshot = TransferAmount;

                // --- Critical Section Start（必須包含檢查、轉帳處理與旗標寫回）---
                bool observedIsDone = IsDone;
                Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 進入檢查 | 唯讀金額=NT${amountSnapshot:N0} | 當下讀到 IsDone={observedIsDone}");

                if (!observedIsDone)
                {
                    if (_processingDelayMs > 0)
                    {
                        Thread.Sleep(_processingDelayMs);
                    }

                    _executedByRequest[requestId - 1] = true;
                    IsDone = true;
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 執行轉帳 NT${amountSnapshot:N0} 並寫回 IsDone=true");
                }
                else
                {
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 略過轉帳。");
                }
                // --- Critical Section End ---
            }
        }
    }
}
