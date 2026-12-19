using System.Diagnostics;

namespace ConcurrencyBasicsTutorial
{
    internal static class LockAndAntipatterns
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：以 private readonly object + lock 修正單元 03 的計數器與轉帳案例 ===");
            RunSafeCounterDemo();

            Console.WriteLine();
            RunSafeTransferDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：實例鎖 vs 靜態鎖的保護範圍對照 ===");
            RunInstanceVsStaticLockDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：鎖定物件反模式實測（字串留用池、typeof 與 lock(this) 外部干擾） ===");
            RunAntipatternsDemo();
        }

        private static void RunSafeCounterDemo()
        {
            const int workerCount = 4;
            const int incrementsPerWorker = 100_000;
            const int expectedTotal = workerCount * incrementsPerWorker;

            // 專用的私有鎖物件（此處為示範區域變數；類別中應宣告為 private readonly object）
            object counterLock = new object();
            int sharedCount = 0;
            Task[] tasks = new Task[workerCount];

            for (int i = 0; i < workerCount; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int step = 0; step < incrementsPerWorker; step++)
                    {
                        lock (counterLock)
                        {
                            sharedCount++;
                        }
                    }
                });
            }

            Task.WaitAll(tasks);

            Console.WriteLine($"[1A] 加鎖後的共享計數器（4 條任務各累加 {incrementsPerWorker:N0} 次）：");
            Console.WriteLine($"  預期總數：{expectedTotal:N0}");
            Console.WriteLine($"  實際結果：{sharedCount:N0}");
            Console.WriteLine($"  遺失更新：{expectedTotal - sharedCount:N0} 次");
            Console.WriteLine("（必然成立：在 lock 獨佔保護下，實際結果精準等於 400,000，遺失更新為 0 次。）");
        }

        private static void RunSafeTransferDemo()
        {
            const int rounds = 3;
            const int clickCount = 3;

            Console.WriteLine($"[1B] 加鎖後的轉帳案例（連續驗證 {rounds} 輪，每輪 {clickCount} 筆並行請求、50 ms 模擬延遲）：");

            for (int round = 1; round <= rounds; round++)
            {
                SafeTransaction transaction = new SafeTransaction(transferAmount: 1_000, processingDelayMs: 50);
                Task[] tasks = new Task[clickCount];

                Console.WriteLine($"--- 第 {round} 輪 ---");
                for (int i = 0; i < clickCount; i++)
                {
                    int requestId = i + 1;
                    tasks[i] = Task.Run(() => transaction.Transfer(requestId));
                }

                Task.WaitAll(tasks);

                Console.WriteLine($"  第 {round} 輪統計：預期轉帳 1 次（NT$1,000），實際轉帳 {transaction.ActualTransferCount} 次（共 NT${transaction.ActualTransferCount * transaction.TransferAmount:N0}），最終 IsDone = {transaction.IsDone}。");
            }

            Console.WriteLine("（必然成立：每一輪無論哪個請求先搶到鎖，都只會成功轉帳 1 次，其餘請求排隊進入後讀到 IsDone == true 自動略過。）");
        }

        private static void RunInstanceVsStaticLockDemo()
        {
            SafeTransaction.ResetGlobalCount();

            SafeTransaction orderA = new SafeTransaction(transferAmount: 1_000, processingDelayMs: 60);
            SafeTransaction orderB = new SafeTransaction(transferAmount: 2_000, processingDelayMs: 60);

            // 兩筆不同訂單各自使用實例鎖 _instanceLock，可同時處理；
            // 但累加跨實例共享的靜態計數器時，透過 static readonly object s_globalLock 同步。
            Task[] tasks =
            [
                Task.Run(() => orderA.Transfer(requestId: 1)),
                Task.Run(() => orderA.Transfer(requestId: 2)),
                Task.Run(() => orderB.Transfer(requestId: 1)),
                Task.Run(() => orderB.Transfer(requestId: 2))
            ];

            Task.WaitAll(tasks);

            Console.WriteLine($"orderA 實例轉帳次數：{orderA.ActualTransferCount}（由實例鎖保護）");
            Console.WriteLine($"orderB 實例轉帳次數：{orderB.ActualTransferCount}（由實例鎖保護）");
            Console.WriteLine($"全站靜態總轉帳次數：{SafeTransaction.GlobalTransferCount}（由 static readonly 鎖保護，預期 2）");
        }

        private static void RunAntipatternsDemo()
        {
            // 反模式 1 & 2：字串留用池（String Intern Pool）與 typeof(...) 全域共用
            bool sameStringRef = object.ReferenceEquals(ModuleAlpha.LockKey, ModuleBeta.LockKey);
            bool sameTypeRef = object.ReferenceEquals(typeof(SafeTransaction), typeof(SafeTransaction));

            Console.WriteLine("[3A] 字串留用池與 typeof(...) 全域共用實測：");
            Console.WriteLine($"  object.ReferenceEquals(ModuleAlpha.LockKey, ModuleBeta.LockKey) = {sameStringRef}");
            Console.WriteLine("  → 兩個毫不相干的類別都寫 \"my-lock\"，受字串留用池影響其實鎖到同一個物件實例！");
            Console.WriteLine($"  object.ReferenceEquals(typeof(SafeTransaction), typeof(SafeTransaction)) = {sameTypeRef}");
            Console.WriteLine("  → typeof(...) 取得的是行程中共用的 Type 物件，任何外部程式都拿得到同一把鎖。");

            // 反模式 3：lock(this) 遭外部程式碼同步鎖定干擾
            Console.WriteLine();
            Console.WriteLine("[3B] lock(this) 遭外部程式碼干擾實測：");
            UnsafeLockThisAccount account = new UnsafeLockThisAccount();
            using ManualResetEventSlim externalLockAcquired = new ManualResetEventSlim(false);
            Stopwatch depositWatch = new Stopwatch();

            Task externalCaller = Task.Run(() =>
            {
                // 模擬外部程式碼也對這個公開實例做 lock(account)
                lock (account)
                {
                    Console.WriteLine("  [外部程式] 取得 lock(account)，刻意持有 250 ms...");
                    externalLockAcquired.Set();
                    Thread.Sleep(250);
                    Console.WriteLine("  [外部程式] 釋放 lock(account)。");
                }
            });

            Task internalDeposit = Task.Run(() =>
            {
                externalLockAcquired.Wait();
                depositWatch.Start();
                account.Deposit(100);
                depositWatch.Stop();
            });

            Task.WaitAll(externalCaller, internalDeposit);
            Console.WriteLine($"  [觀測結果] account.Deposit(100) 內部只做一次加法，卻被迫等待了約 {depositWatch.ElapsedMilliseconds} ms，目前餘額 = {account.Balance}。");
            Console.WriteLine("  （若外部鎖住 account 後又等待內部資源，便會直接演變成 Deadlock！）");
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 04 修改練習參考解：將 lock(this) 與 lock(\"key\") 改寫為私有 readonly 鎖 ===");

            SafeRewardVault.ResetTotalClaimedCount();
            SafeRewardVault vaultA = new SafeRewardVault("新人禮包");
            SafeRewardVault vaultB = new SafeRewardVault("週年慶禮包");

            // 驗證 1：即使外部程式刻意 lock(vaultA) 200 ms，內部改用私有 _instanceLock 後完全不受干擾
            using ManualResetEventSlim externalLockAcquired = new ManualResetEventSlim(false);
            Stopwatch claimWatch = new Stopwatch();

            Task externalLockTask = Task.Run(() =>
            {
                lock (vaultA)
                {
                    externalLockAcquired.Set();
                    Thread.Sleep(200);
                }
            });

            Task[] claimTasks = new Task[8];
            Task launchClaims = Task.Run(() =>
            {
                externalLockAcquired.Wait();
                claimWatch.Start();

                for (int i = 0; i < 4; i++)
                {
                    int requestId = i + 1;
                    claimTasks[i] = Task.Run(() => vaultA.TryClaim(requestId));
                    claimTasks[i + 4] = Task.Run(() => vaultB.TryClaim(requestId));
                }

                Task.WaitAll(claimTasks);
                claimWatch.Stop();
            });

            Task.WaitAll(externalLockTask, launchClaims);

            Console.WriteLine();
            Console.WriteLine($"vaultA（{vaultA.RewardName}）實例發放次數：{vaultA.ClaimedCount}（預期 1），IsClaimed = {vaultA.IsClaimed}");
            Console.WriteLine($"vaultB（{vaultB.RewardName}）實例發放次數：{vaultB.ClaimedCount}（預期 1），IsClaimed = {vaultB.IsClaimed}");
            Console.WriteLine($"全站靜態總發放次數（TotalClaimedCount）：{SafeRewardVault.TotalClaimedCount}（預期 2）");
            Console.WriteLine($"外部持有 lock(vaultA) 200 ms 期間，內部 8 筆並行領獎耗時：{claimWatch.ElapsedMilliseconds} ms（不受外部 lock(vaultA) 阻塞）");
        }

        private sealed class SafeTransaction
        {
            // 實例鎖：保護這個 Transaction 實例自己的 IsDone 與 ActualTransferCount
            private readonly object _instanceLock = new object();

            // 靜態鎖：保護整個型別共享的 s_globalTransferCount
            private static readonly object s_globalLock = new object();
            private static int s_globalTransferCount;

            private readonly int _processingDelayMs;

            public int TransferAmount { get; }
            public bool IsDone { get; private set; }
            public int ActualTransferCount { get; private set; }

            public static int GlobalTransferCount
            {
                get
                {
                    lock (s_globalLock)
                    {
                        return s_globalTransferCount;
                    }
                }
            }

            public static void ResetGlobalCount()
            {
                lock (s_globalLock)
                {
                    s_globalTransferCount = 0;
                }
            }

            public SafeTransaction(int transferAmount, int processingDelayMs)
            {
                TransferAmount = transferAmount;
                _processingDelayMs = processingDelayMs;
            }

            public void Transfer(int requestId)
            {
                int tid = Environment.CurrentManagedThreadId;
                bool transferred = false;

                // 獨佔鎖定整個臨界區段：從 if (!IsDone) 檢查到寫回 IsDone = true
                lock (_instanceLock)
                {
                    if (!IsDone)
                    {
                        Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 取得鎖並讀到 IsDone == false，開始轉帳...");
                        if (_processingDelayMs > 0)
                        {
                            Thread.Sleep(_processingDelayMs);
                        }

                        ActualTransferCount++;
                        IsDone = true;
                        transferred = true;
                        Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 完成轉帳 NT${TransferAmount:N0} 並設為 IsDone = true。");
                    }
                    else
                    {
                        Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 排隊後讀到 IsDone == true，略過重複轉帳。");
                    }
                }

                // 跨實例的靜態統計另由靜態鎖保護（不與實例鎖巢狀嵌套，避免鎖範圍擴大）
                if (transferred)
                {
                    lock (s_globalLock)
                    {
                        s_globalTransferCount++;
                    }
                }
            }
        }

        private static class ModuleAlpha
        {
            public const string LockKey = "my-lock";
        }

        private static class ModuleBeta
        {
            public const string LockKey = "my-lock";
        }

        private sealed class UnsafeLockThisAccount
        {
            public int Balance { get; private set; }

            public void Deposit(int amount)
            {
                // 反模式示範：切勿在正式程式中寫 lock (this)
                lock (this)
                {
                    Balance += amount;
                }
            }
        }

        private sealed class SafeRewardVault
        {
            // 正確做法 1：私有 readonly 實例鎖，保護單一禮包的領取狀態
            private readonly object _instanceLock = new object();

            // 正確做法 2：私有 static readonly 靜態鎖，保護跨所有禮包實例的總發放統計
            private static readonly object s_totalLock = new object();
            private static int s_totalClaimedCount;

            public string RewardName { get; }
            public bool IsClaimed { get; private set; }
            public int ClaimedCount { get; private set; }

            public static int TotalClaimedCount
            {
                get
                {
                    lock (s_totalLock)
                    {
                        return s_totalClaimedCount;
                    }
                }
            }

            public static void ResetTotalClaimedCount()
            {
                lock (s_totalLock)
                {
                    s_totalClaimedCount = 0;
                }
            }

            public SafeRewardVault(string rewardName)
            {
                RewardName = rewardName;
            }

            public bool TryClaim(int requestId)
            {
                bool granted = false;

                lock (_instanceLock)
                {
                    if (!IsClaimed)
                    {
                        Thread.Sleep(20); // 模擬簡短發放處理
                        IsClaimed = true;
                        ClaimedCount++;
                        granted = true;
                        Console.WriteLine($"  [{RewardName}] 請求 #{requestId} 成功領取！");
                    }
                    else
                    {
                        Console.WriteLine($"  [{RewardName}] 請求 #{requestId} 已被領取，略過。");
                    }
                }

                if (granted)
                {
                    lock (s_totalLock)
                    {
                        s_totalClaimedCount++;
                    }
                }

                return granted;
            }
        }
    }
}
