namespace ConcurrencyBasicsTutorial
{
    /// <summary>
    /// 單元 06 綜合修改練習起手式（dotnet run -- 06-exercise）。
    /// 本檔故意埋入 4 個並發地雷（TODO 1～4），請依序修補後重新執行驗證。
    /// 完成後可對照 DeadlockAndIntegration.cs 的 RunExerciseAnswer（06-answer）。
    /// </summary>
    internal static class DeadlockAndIntegrationExercise
    {
        public static void Run()
        {
            Console.WriteLine("=== 單元 06 綜合修改練習（你的實作版本） ===");

            ExerciseWallet alice = new ExerciseWallet(id: 1, name: "Alice", initialBalance: 1_000);
            ExerciseWallet bob = new ExerciseWallet(id: 2, name: "Bob", initialBalance: 1_000);
            ExerciseTradingHub hub = new ExerciseTradingHub();

            const int transactionCount = 6;
            Task[] tasks = new Task[transactionCount];

            for (int i = 0; i < transactionCount; i++)
            {
                // TODO 1（地雷 1：迴圈捕獲變數）
                // 目前 Lambda 直接捕獲迴圈變數 i，導致多條任務讀到重複或超出範圍的 6。
                // 請在迴圈內建立區域變數（例如 int txId = i;），並改用 txId 判斷方向與傳入 ExecuteTransfer。
                bool aliceToBob = i % 2 == 0;
                ExerciseWallet from = aliceToBob ? alice : bob;
                ExerciseWallet to = aliceToBob ? bob : alice;

                int txId = i;
                tasks[i] = Task.Run(() => hub.ExecuteTransfer(txId, from, to, amount: 100));
            }

            // 逾時保護：若尚未修補 TODO 2 造成 Deadlock，2 秒後安全中止不卡死終端機。
            bool allCompleted = Task.WaitAll(tasks, TimeSpan.FromSeconds(2));
            if (!allCompleted)
            {
                Console.WriteLine("  [未通過] 超過 2 秒仍未完成——偵測到 Deadlock！請修補 TODO 2（依 Id 固定加鎖順序）。");
                return;
            }

            int[] sortedTxIds = hub.GetSortedProcessedTxIds();
            bool idsOk = sortedTxIds.SequenceEqual(new[] { 0, 1, 2, 3, 4, 5 });
            bool countOk = hub.CompletedTransfers == 6;
            bool balanceOk = alice.Balance == 1_000 && bob.Balance == 1_000;

            Console.WriteLine($"[驗證 1] 請求編號（排序後）：[{string.Join(", ", sortedTxIds)}] -> {(idsOk ? "PASS" : "FAIL（預期 0, 1, 2, 3, 4, 5）")}");
            Console.WriteLine($"[驗證 2] 完成筆數：{hub.CompletedTransfers} -> {(countOk ? "PASS" : "FAIL（預期 6）")}");
            Console.WriteLine($"[驗證 3] 帳戶餘額：Alice={alice.Balance:N0}, Bob={bob.Balance:N0}, 總額={alice.Balance + bob.Balance:N0} -> {(balanceOk ? "PASS" : "FAIL（預期各 1,000）")}");
        }

        private sealed class ExerciseWallet
        {
            public int Id { get; }
            public string Name { get; }
            public int Balance { get; private set; }
            public Lock SyncLock { get; } = new();

            public ExerciseWallet(int id, string name, int initialBalance)
            {
                Id = id;
                Name = name;
                Balance = initialBalance;
            }

            public void WithdrawUnsafe(int amount) => Balance -= amount;
            public void DepositUnsafe(int amount) => Balance += amount;
        }

        private sealed class ExerciseTradingHub
        {
            // TODO 4（地雷 4：字串鎖反模式）
            // 請新增 private readonly Lock _statsLock = new(); 來取代下方的 lock ("trade-stats")。
            private readonly Lock _statsLock = new();
            private readonly List<int> _processedTxIds = new();

            public int CompletedTransfers { get; private set; }

            public void ExecuteTransfer(int txId, ExerciseWallet from, ExerciseWallet to, int amount)
            {
                // TODO 2（地雷 2：相反加鎖順序造成 Deadlock）
                // 請先處理 from.Id == to.Id 直接 return，
                // 再依 Id 由小到大決定 first 與 second，改為先鎖 first.SyncLock、再鎖 second.SyncLock。

                if (from.Id == to.Id)
                    return;

                ExerciseWallet first = from.Id < to.Id ? from : to;
                ExerciseWallet second = from.Id < to.Id ? to : from;

                string receipt = $"Tx #{txId} ({from.Name} -> {to.Name}, {amount})";

                lock (first.SyncLock)
                {
                    Thread.Sleep(20); // 刻意放大重疊視窗，方便觀察 Deadlock；修好後可保留或移除
                    lock (to.SyncLock)
                    {
                        // TODO 3（地雷 3：臨界區過長）
                        // 請把不碰共享狀態的收據字串組裝與 Console.WriteLine 移到鎖外。

                        if (from.Balance >= amount)
                        {
                            from.WithdrawUnsafe(amount);
                            to.DepositUnsafe(amount);
                        }

                        // TODO 4（地雷 4）：改用私有 Lock _statsLock，且不要巢狀包在帳戶鎖裡面
                    }
                }

                lock (_statsLock)
                {
                    CompletedTransfers++;
                    _processedTxIds.Add(txId);
                }

                Console.WriteLine($"  [完成] Thread #{Environment.CurrentManagedThreadId:D2} {receipt}");
            }

            public int[] GetSortedProcessedTxIds()
            {
                // TODO 4：同步改用 _statsLock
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
