using System.Diagnostics;

namespace ConcurrencyBasicsTutorial
{
    internal static class DeadlockAndIntegration
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：臨界區要短（把耗時計算／I/O 移出鎖外） ===");
            RunShortVsLongCriticalSectionDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：雙鎖 Deadlock 安全逾時重現 vs 固定加鎖順序解法 ===");
            RunDeadlockAndOrderedLockDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：綜合實戰案例（迴圈捕獲變數 + 一次性領獎 Race Condition 前後對照） ===");
            RunIntegratedRewardDemo();
        }

        private static void RunShortVsLongCriticalSectionDemo()
        {
            const int workerCount = 4;
            const int prepWorkMs = 60;

            Lock longSectionLock = new();
            int longCompleted = 0;
            Stopwatch swLong = Stopwatch.StartNew();
            Task[] longTasks = new Task[workerCount];
            for (int i = 0; i < workerCount; i++)
            {
                longTasks[i] = Task.Run(() =>
                {
                    // 反例：把不碰共享狀態的耗時準備工作也包進鎖內，迫使所有執行緒排隊
                    lock (longSectionLock)
                    {
                        Thread.Sleep(prepWorkMs);
                        longCompleted++;
                    }
                });
            }
            Task.WaitAll(longTasks);
            swLong.Stop();

            Lock shortSectionLock = new();
            int shortCompleted = 0;
            Stopwatch swShort = Stopwatch.StartNew();
            Task[] shortTasks = new Task[workerCount];
            for (int i = 0; i < workerCount; i++)
            {
                shortTasks[i] = Task.Run(() =>
                {
                    // 正確：耗時準備／組裝工作留在鎖外並行執行
                    Thread.Sleep(prepWorkMs);

                    // 鎖內只保留真正讀寫共享狀態的極短步驟
                    lock (shortSectionLock)
                    {
                        shortCompleted++;
                    }
                });
            }
            Task.WaitAll(shortTasks);
            swShort.Stop();

            Console.WriteLine($"[1A] 耗時準備 ({prepWorkMs} ms × {workerCount} 筆) 放鎖內：完成 {longCompleted} 筆，總耗時約 {swLong.ElapsedMilliseconds} ms（被迫排隊串行化）。");
            Console.WriteLine($"[1B] 耗時準備移出鎖外、只鎖狀態寫入：完成 {shortCompleted} 筆，總耗時約 {swShort.ElapsedMilliseconds} ms（鎖外可並行）。");
            Console.WriteLine("（必然成立：兩種寫法完成數皆精準為 4 筆，且縮短臨界區後耗時顯著低於將耗時工作包進鎖內的版本。）");
        }

        private static void RunDeadlockAndOrderedLockDemo()
        {
            Console.WriteLine("[2A] 相反加鎖順序（A -> B 與 B -> A）＋ TryEnter(300 ms) 安全逾時偵測：");
            Lock lockA = new();
            Lock lockB = new();
            using ManualResetEventSlim aAcquired = new ManualResetEventSlim(false);
            using ManualResetEventSlim bAcquired = new ManualResetEventSlim(false);

            bool task1TimedOut = false;
            bool task2TimedOut = false;

            Task taskAB = Task.Run(() =>
            {
                using (lockA.EnterScope())
                {
                    Console.WriteLine($"  [任務 A->B] Thread #{Environment.CurrentManagedThreadId:D2} 已持有 Lock A，準備搶 Lock B...");
                    aAcquired.Set();
                    bAcquired.Wait(); // 確保另一條執行緒已持有 Lock B，穩定重現互等情境

                    if (lockB.TryEnter(TimeSpan.FromMilliseconds(300)))
                    {
                        try
                        {
                            Console.WriteLine("  [任務 A->B] 成功同時持有 Lock A 與 Lock B。");
                        }
                        finally
                        {
                            lockB.Exit();
                        }
                    }
                    else
                    {
                        task1TimedOut = true;
                        Console.WriteLine($"  [任務 A->B] Thread #{Environment.CurrentManagedThreadId:D2} 等待 Lock B 逾時 300 ms！偵測到潛在 Deadlock，安全退出並釋放 Lock A。");
                    }
                }
            });

            Task taskBA = Task.Run(() =>
            {
                using (lockB.EnterScope())
                {
                    Console.WriteLine($"  [任務 B->A] Thread #{Environment.CurrentManagedThreadId:D2} 已持有 Lock B，準備搶 Lock A...");
                    bAcquired.Set();
                    aAcquired.Wait(); // 確保另一條執行緒已持有 Lock A，穩定重現互等情境

                    if (lockA.TryEnter(TimeSpan.FromMilliseconds(300)))
                    {
                        try
                        {
                            Console.WriteLine("  [任務 B->A] 成功同時持有 Lock B 與 Lock A。");
                        }
                        finally
                        {
                            lockA.Exit();
                        }
                    }
                    else
                    {
                        task2TimedOut = true;
                        Console.WriteLine($"  [任務 B->A] Thread #{Environment.CurrentManagedThreadId:D2} 等待 Lock A 逾時 300 ms！偵測到潛在 Deadlock，安全退出並釋放 Lock B。");
                    }
                }
            });

            Task.WaitAll(taskAB, taskBA);
            Console.WriteLine($"  2A 結果：taskAB 逾時={task1TimedOut}，taskBA 逾時={task2TimedOut}（兩者若改用無逾時 lock 將永久卡死；本示範以 TryEnter 安全結束）。");

            Console.WriteLine();
            Console.WriteLine("[2B] 固定加鎖順序解法（一律依帳戶 Id 由小到大加鎖）：");
            BankAccount accountA = new BankAccount(id: 1, name: "帳戶 A", initialBalance: 1_000);
            BankAccount accountB = new BankAccount(id: 2, name: "帳戶 B", initialBalance: 1_000);

            Task transferAB = Task.Run(() => OrderedTransfer(accountA, accountB, 200));
            Task transferBA = Task.Run(() => OrderedTransfer(accountB, accountA, 150));
            Task.WaitAll(transferAB, transferBA);

            Console.WriteLine($"  轉帳完成：{accountA.Name} 餘額={accountA.Balance:N0}，{accountB.Name} 餘額={accountB.Balance:N0}，總金額={accountA.Balance + accountB.Balance:N0}（預期 A=950、B=1,050、總額=2,000）。");
            Console.WriteLine("（必然成立：依 Id 排序後兩條任務皆先鎖 Id=1 再鎖 Id=2，絕不形成循環等待，雙方順利完成且總金額守恆。）");
        }

        private static void OrderedTransfer(BankAccount from, BankAccount to, int amount)
        {
            if (from.Id == to.Id)
            {
                return;
            }

            // 全域一致加鎖順序：無論轉出／轉入方向，永遠先鎖 Id 較小者，再鎖 Id 較大者
            BankAccount first = from.Id < to.Id ? from : to;
            BankAccount second = from.Id < to.Id ? to : from;

            lock (first.SyncLock)
            {
                Thread.Sleep(20); // 即使刻意放大持鎖重疊視窗，也不會形成死結
                lock (second.SyncLock)
                {
                    if (from.Balance >= amount)
                    {
                        from.WithdrawUnsafe(amount);
                        to.DepositUnsafe(amount);
                        Console.WriteLine($"  [固定順序] Thread #{Environment.CurrentManagedThreadId:D2} 完成 {from.Name} -> {to.Name} 轉帳 {amount}（鎖序：Id {first.Id} -> Id {second.Id}）。");
                    }
                }
            }
        }

        private static void RunIntegratedRewardDemo()
        {
            const int requestCount = 6;
            const int rewardAmount = 500;

            Console.WriteLine("[3A] Before（問題版：迴圈直接捕獲 i ＋ 未加鎖 Check-Then-Act）：");
            BrokenRewardVault brokenVault = new BrokenRewardVault();
            using ManualResetEventSlim startGate = new ManualResetEventSlim(false);
            int minConcurrent = Math.Min(requestCount, Math.Max(1, Environment.ProcessorCount));
            int readyCount = 0;
            Task[] brokenTasks = new Task[requestCount];
            for (int i = 0; i < requestCount; i++)
            {
                // 地雷 1：直接捕獲迴圈變數 i，並行任務經常讀到重複或超出範圍的 6
                brokenTasks[i] = Task.Run(() =>
                {
                    if (Interlocked.Increment(ref readyCount) >= minConcurrent)
                    {
                        startGate.Set();
                    }

                    startGate.Wait(); // 讓多條請求同時湧入，穩定重現競態視窗
                    brokenVault.ClaimReward(i, rewardAmount);
                });
            }
            Task.WaitAll(brokenTasks);
            Console.WriteLine($"  Before 統計：觀察到的請求編號=[{string.Join(", ", brokenVault.ObservedRequestIds)}]");
            Console.WriteLine($"  Before 結果：預期發放 1 次（500 金幣），實際發放 {brokenVault.ClaimCount} 次（餘額 {brokenVault.Balance} 金幣，IsClaimed={brokenVault.IsClaimed}）。");

            Console.WriteLine();
            Console.WriteLine("[3B] After（傳統 private readonly object 鎖 ＋ 區域變數複製 ＋ 短臨界區）：");
            ObjectLockRewardVault objectVault = new ObjectLockRewardVault();
            Task[] objectTasks = new Task[requestCount];
            for (int i = 0; i < requestCount; i++)
            {
                int requestId = i; // 修正 1：每次迭代獨立區域變數
                objectTasks[i] = Task.Run(() => objectVault.ClaimReward(requestId, rewardAmount));
            }
            Task.WaitAll(objectTasks);
            int[] objectIds = objectVault.GetSortedObservedRequestIds();
            Console.WriteLine($"  After(object) 統計：排序後請求編號=[{string.Join(", ", objectIds)}]");
            Console.WriteLine($"  After(object) 結果：實際發放 {objectVault.ClaimCount} 次（餘額 {objectVault.Balance} 金幣，IsClaimed={objectVault.IsClaimed}）。");

            Console.WriteLine();
            Console.WriteLine("[3C] After（.NET 10 private readonly Lock ＋ 區域變數複製 ＋ 短臨界區）：");
            ModernLockRewardVault modernVault = new ModernLockRewardVault();
            Task[] modernTasks = new Task[requestCount];
            for (int i = 0; i < requestCount; i++)
            {
                int requestId = i; // 修正 1：每次迭代獨立區域變數
                modernTasks[i] = Task.Run(() => modernVault.ClaimReward(requestId, rewardAmount));
            }
            Task.WaitAll(modernTasks);
            int[] modernIds = modernVault.GetSortedObservedRequestIds();
            Console.WriteLine($"  After(Lock)   統計：排序後請求編號=[{string.Join(", ", modernIds)}]");
            Console.WriteLine($"  After(Lock)   結果：實際發放 {modernVault.ClaimCount} 次（餘額 {modernVault.Balance} 金幣，IsClaimed={modernVault.IsClaimed}）。");
            Console.WriteLine("（必然成立：3B 與 3C 皆涵蓋請求 0..5 各一次，且僅發放 1 次、餘額精準為 500 金幣、IsClaimed=True。）");
            Console.WriteLine("（提醒：若在 lock 區塊內寫 await 會直接觸發編譯錯誤 CS1996；需要跨 await 協調時應改用後續課程介紹的 SemaphoreSlim。）");
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 06 修改練習參考解：一次修補捕獲變數、固定加鎖順序、短臨界區與 .NET 10 Lock ===");

            PlayerWallet alice = new PlayerWallet(id: 1, name: "Alice", initialBalance: 1_000);
            PlayerWallet bob = new PlayerWallet(id: 2, name: "Bob", initialBalance: 1_000);
            SafeTradingHub hub = new SafeTradingHub();

            const int transactionCount = 6;
            Task[] tasks = new Task[transactionCount];
            for (int i = 0; i < transactionCount; i++)
            {
                int txId = i; // 修正 1：複製區域變數，避免閉包捕獲共享的迴圈變數 i
                bool aliceToBob = txId % 2 == 0;
                PlayerWallet from = aliceToBob ? alice : bob;
                PlayerWallet to = aliceToBob ? bob : alice;

                tasks[i] = Task.Run(() => hub.ExecuteTransfer(txId, from, to, amount: 100));
            }

            Task.WaitAll(tasks);

            int[] sortedTxIds = hub.GetSortedProcessedTxIds();
            Console.WriteLine($"[驗證 1] 請求編號完整性（排序後）：[{string.Join(", ", sortedTxIds)}]（預期 0, 1, 2, 3, 4, 5 各出現一次）。");
            Console.WriteLine($"[驗證 2] 雙向轉帳無 Deadlock 完成筆數：{hub.CompletedTransfers}（預期 6）。");
            Console.WriteLine($"[驗證 3] 帳戶餘額守恆：{alice.Name}={alice.Balance:N0}，{bob.Name}={bob.Balance:N0}，總額={alice.Balance + bob.Balance:N0}（預期各 1,000、總額 2,000）。");
            Console.WriteLine("（必然成立：6 筆雙向轉帳全部順利完成且無 Deadlock，編號 0..5 各一次，雙方餘額皆為 1,000、總額守恆為 2,000。）");
        }

        private sealed class BankAccount
        {
            public int Id { get; }
            public string Name { get; }
            public int Balance { get; private set; }
            public Lock SyncLock { get; } = new();

            public BankAccount(int id, string name, int initialBalance)
            {
                Id = id;
                Name = name;
                Balance = initialBalance;
            }

            public void WithdrawUnsafe(int amount) => Balance -= amount;
            public void DepositUnsafe(int amount) => Balance += amount;
        }

        private sealed class BrokenRewardVault
        {
            private readonly List<int> _observedRequestIds = new();
            public IReadOnlyList<int> ObservedRequestIds => _observedRequestIds;
            public bool IsClaimed { get; private set; }
            public int ClaimCount { get; private set; }
            public int Balance { get; private set; }

            public void ClaimReward(int requestId, int amount)
            {
                // 故意不保護共享集合與 IsClaimed，以便觀察捕獲變數與 Race Condition
                lock (_observedRequestIds)
                {
                    _observedRequestIds.Add(requestId);
                }

                if (!IsClaimed)
                {
                    Thread.Sleep(50); // 模擬檢查與寫入之間的處理延遲
                    Console.WriteLine($"  [Before 重複發放] Thread #{Environment.CurrentManagedThreadId:D2}（讀到請求 #{requestId}）通過 !IsClaimed 檢查，發放 {amount} 金幣！");
                    Balance += amount;
                    ClaimCount++;
                    IsClaimed = true;
                }
            }
        }

        private sealed class ObjectLockRewardVault
        {
            private readonly object _locker = new object();
            private readonly List<int> _observedRequestIds = new();

            public bool IsClaimed { get; private set; }
            public int ClaimCount { get; private set; }
            public int Balance { get; private set; }

            public void ClaimReward(int requestId, int amount)
            {
                // 無須共享鎖的準備工作放在鎖外（保持臨界區簡短）
                string auditTag = $"REQ-{requestId:D2}";
                _ = auditTag.Length;

                lock (_locker)
                {
                    _observedRequestIds.Add(requestId);
                    if (!IsClaimed)
                    {
                        Balance += amount;
                        ClaimCount++;
                        IsClaimed = true;
                    }
                }
            }

            public int[] GetSortedObservedRequestIds()
            {
                lock (_locker)
                {
                    int[] copy = _observedRequestIds.ToArray();
                    Array.Sort(copy);
                    return copy;
                }
            }
        }

        private sealed class ModernLockRewardVault
        {
            private readonly Lock _lock = new();
            private readonly List<int> _observedRequestIds = new();

            public bool IsClaimed { get; private set; }
            public int ClaimCount { get; private set; }
            public int Balance { get; private set; }

            public void ClaimReward(int requestId, int amount)
            {
                // 無須共享鎖的準備工作放在鎖外（保持臨界區簡短）
                string auditTag = $"REQ-{requestId:D2}";
                _ = auditTag.Length;

                lock (_lock)
                {
                    _observedRequestIds.Add(requestId);
                    if (!IsClaimed)
                    {
                        Balance += amount;
                        ClaimCount++;
                        IsClaimed = true;
                    }
                }
            }

            public int[] GetSortedObservedRequestIds()
            {
                lock (_lock)
                {
                    int[] copy = _observedRequestIds.ToArray();
                    Array.Sort(copy);
                    return copy;
                }
            }
        }

        private sealed class PlayerWallet
        {
            public int Id { get; }
            public string Name { get; }
            public int Balance { get; private set; }
            public Lock SyncLock { get; } = new();

            public PlayerWallet(int id, string name, int initialBalance)
            {
                Id = id;
                Name = name;
                Balance = initialBalance;
            }

            public void WithdrawUnsafe(int amount) => Balance -= amount;
            public void DepositUnsafe(int amount) => Balance += amount;
        }

        private sealed class SafeTradingHub
        {
            private readonly Lock _statsLock = new();
            private readonly List<int> _processedTxIds = new();

            public int CompletedTransfers { get; private set; }

            public void ExecuteTransfer(int txId, PlayerWallet from, PlayerWallet to, int amount)
            {
                if (from.Id == to.Id)
                {
                    return;
                }

                // 修正 2：無關共享狀態的收據字串組裝移出鎖外（短臨界區）
                string receiptHeader = $"Tx #{txId} ({from.Name} -> {to.Name}, {amount})";

                // 修正 3：固定加鎖順序（永遠先鎖 Id 較小者，再鎖 Id 較大者）避免雙向轉帳 Deadlock
                PlayerWallet first = from.Id < to.Id ? from : to;
                PlayerWallet second = from.Id < to.Id ? to : from;

                bool transferred = false;
                lock (first.SyncLock)
                {
                    lock (second.SyncLock)
                    {
                        if (from.Balance >= amount)
                        {
                            from.WithdrawUnsafe(amount);
                            to.DepositUnsafe(amount);
                            transferred = true;
                        }
                    }
                }

                // 修正 4：私有 Lock 保護統計資訊，不使用字串鎖或巢狀持鎖跨模組
                if (transferred)
                {
                    lock (_statsLock)
                    {
                        CompletedTransfers++;
                        _processedTxIds.Add(txId);
                    }

                    Console.WriteLine($"  [完成] Thread #{Environment.CurrentManagedThreadId:D2} {receiptHeader}（鎖序：Id {first.Id} -> Id {second.Id}）");
                }
            }

            public int[] GetSortedProcessedTxIds()
            {
                lock (_statsLock)
                {
                    int[] copy = _processedTxIds.ToArray();
                    Array.Sort(copy);
                    return copy;
                }
            }
        }
    }
}
