using System.Diagnostics;

namespace ConcurrencyBasicsTutorial
{
    internal static class MonitorAndDotnetLock
    {
        public static void Run()
        {
            Console.WriteLine("=== 示範 1：臨界區拋出例外時的鎖釋放對照（Monitor + lockTaken vs lock (object)） ===");
            RunExceptionReleaseComparisonDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 2：.NET 9 / .NET 10 System.Threading.Lock（lock 與 EnterScope() 互通與例外安全） ===");
            RunDotnetLockAndEnterScopeDemo();

            Console.WriteLine();
            Console.WriteLine("=== 示範 3：System.Threading.Lock 的 TryEnter 非阻塞／逾時嘗試與 IsHeldByCurrentThread ===");
            RunDotnetLockTryEnterDemo();
        }

        private static void RunExceptionReleaseComparisonDemo()
        {
            Console.WriteLine("[1A] 手動 Monitor.Enter(locker, ref lockTaken) + try/finally：");
            ManualMonitorProcessor manualProcessor = new ManualMonitorProcessor();
            RunThreeRequestsWithFirstFailing(
                requestId => manualProcessor.Process(requestId, shouldFail: requestId == 1),
                () => manualProcessor.SuccessCount);

            Console.WriteLine();
            Console.WriteLine("[1B] 傳統 lock (object)（編譯器展開為相同 Monitor + lockTaken + try/finally 模式）：");
            TraditionalLockProcessor traditionalProcessor = new TraditionalLockProcessor();
            RunThreeRequestsWithFirstFailing(
                requestId => traditionalProcessor.Process(requestId, shouldFail: requestId == 1),
                () => traditionalProcessor.SuccessCount);

            Console.WriteLine("（必然成立：兩種寫法在第 1 筆請求於臨界區內拋出例外後，皆會透過 finally 釋放鎖，使第 2、3 筆請求順利完成，成功數必為 2。）");
        }

        private static void RunThreeRequestsWithFirstFailing(Action<int> invokeRequest, Func<int> getSuccessCount)
        {
            // 先讓請求 #1 在背景執行緒中進入臨界區並拋出例外，再啟動請求 #2、#3 驗證鎖已釋放不卡死。
            Task failingTask = Task.Run(() =>
            {
                try
                {
                    invokeRequest(1);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"  [請求 #1] Thread #{Environment.CurrentManagedThreadId:D2} 捕捉到例外：{ex.Message}");
                }
            });
            failingTask.Wait();

            Task[] followUpTasks =
            {
                Task.Run(() => invokeRequest(2)),
                Task.Run(() => invokeRequest(3))
            };
            Task.WaitAll(followUpTasks);

            Console.WriteLine($"  結果統計：預期成功 2 筆，實際成功 {getSuccessCount()} 筆（未因例外造成鎖洩漏或卡死）。");
        }

        private static void RunDotnetLockAndEnterScopeDemo()
        {
            const int incrementsPerWorker = 50_000;
            const int expectedTotal = 4 * incrementsPerWorker;

            ModernLockCounter counter = new ModernLockCounter();
            Task[] tasks =
            {
                Task.Run(() => counter.IncrementWithLockStatement(incrementsPerWorker)),
                Task.Run(() => counter.IncrementWithLockStatement(incrementsPerWorker)),
                Task.Run(() => counter.IncrementWithEnterScope(incrementsPerWorker)),
                Task.Run(() => counter.IncrementWithEnterScope(incrementsPerWorker))
            };

            Task.WaitAll(tasks);

            Console.WriteLine($"[2A] 2 條任務用 lock (_lock) + 2 條任務用 using (_lock.EnterScope())（各 {incrementsPerWorker:N0} 次）：");
            Console.WriteLine($"  預期總數：{expectedTotal:N0}");
            Console.WriteLine($"  實際結果：{counter.Count:N0}");
            Console.WriteLine($"  遺失更新：{expectedTotal - counter.Count:N0} 次");
            Console.WriteLine($"  鎖內 IsHeldByCurrentThread 觀測：{counter.ObservedHeldInsideLock}；鎖外觀測：{counter.IsLockHeldNow()}");

            Console.WriteLine();
            Console.WriteLine("[2B] using (_lock.EnterScope()) 在臨界區拋出例外後自動 Dispose 釋放鎖：");
            try
            {
                counter.FailInsideEnterScope();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  捕捉到例外：{ex.Message}");
            }

            Console.WriteLine($"  例外離開後目前執行緒是否仍持有鎖：{counter.IsLockHeldNow()}");
            Task followUp = Task.Run(() => counter.IncrementWithEnterScope(1));
            followUp.Wait();
            Console.WriteLine($"  後續執行緒順利取得鎖並累加 1 次，最新計數：{counter.Count:N0}（預期 {expectedTotal + 1:N0}）。");
            Console.WriteLine("（提醒：若將 Lock 實例轉型成 object 再 lock ((object)_lock)，編譯器會發出 CS9216 警告並退回 Monitor 鎖定機制，詳見教材說明。）");
        }

        private static void RunDotnetLockTryEnterDemo()
        {
            Lock demoLock = new();
            using ManualResetEventSlim holderEntered = new ManualResetEventSlim(false);

            Task holderTask = Task.Run(() =>
            {
                using (demoLock.EnterScope())
                {
                    Console.WriteLine($"  [背景持有者] Thread #{Environment.CurrentManagedThreadId:D2} 已取得 Lock（IsHeldByCurrentThread={demoLock.IsHeldByCurrentThread}），持有 200 ms...");
                    holderEntered.Set();
                    Thread.Sleep(200);
                    Console.WriteLine($"  [背景持有者] Thread #{Environment.CurrentManagedThreadId:D2} 即將釋放 Lock。");
                }
            });

            // 確保背景執行緒已確實持有鎖後，主執行緒再進行 TryEnter 測試。
            holderEntered.Wait();

            bool immediateResult = demoLock.TryEnter();
            Console.WriteLine($"  [主執行緒] 立即 TryEnter() 結果：{immediateResult}（不阻塞直接返回）");

            Stopwatch sw = Stopwatch.StartNew();
            bool shortTimeoutResult = demoLock.TryEnter(TimeSpan.FromMilliseconds(40));
            sw.Stop();
            Console.WriteLine($"  [主執行緒] TryEnter(40 ms) 結果：{shortTimeoutResult}（等待約 {sw.ElapsedMilliseconds} ms 後放棄）");

            Stopwatch waitSw = Stopwatch.StartNew();
            bool longTimeoutResult = demoLock.TryEnter(TimeSpan.FromMilliseconds(400));
            waitSw.Stop();

            if (longTimeoutResult)
            {
                try
                {
                    Console.WriteLine($"  [主執行緒] TryEnter(400 ms) 結果：True（等待約 {waitSw.ElapsedMilliseconds} ms 後取得鎖，IsHeldByCurrentThread={demoLock.IsHeldByCurrentThread}）");
                }
                finally
                {
                    demoLock.Exit();
                }
            }

            holderTask.Wait();
            Console.WriteLine($"  [主執行緒] Exit() 後 IsHeldByCurrentThread={demoLock.IsHeldByCurrentThread}。");
            Console.WriteLine("（必然成立：持有期間立即 TryEnter() 與 40 ms 逾時皆回傳 False；400 ms 逾時必於釋放後取得鎖回傳 True，並於 finally 呼叫 Exit() 釋放。）");
        }

        public static void RunExerciseAnswer()
        {
            Console.WriteLine("=== 單元 05 修改練習參考解：將傳統 object 鎖升級為 .NET 10 System.Threading.Lock ===");

            const int incrementsPerWorker = 50_000;
            const int expectedRestocked = 4 * incrementsPerWorker;

            ModernInventoryService inventory = new ModernInventoryService();

            // 1. 驗證 lock (_lock) 與 using (_lock.EnterScope()) 共用同一把 System.Threading.Lock 保護庫存
            Task[] restockTasks =
            {
                Task.Run(() =>
                {
                    for (int i = 0; i < incrementsPerWorker; i++)
                    {
                        inventory.RestockWithLockStatement(1);
                    }
                }),
                Task.Run(() =>
                {
                    for (int i = 0; i < incrementsPerWorker; i++)
                    {
                        inventory.RestockWithLockStatement(1);
                    }
                }),
                Task.Run(() =>
                {
                    for (int i = 0; i < incrementsPerWorker; i++)
                    {
                        inventory.RestockWithEnterScope(1);
                    }
                }),
                Task.Run(() =>
                {
                    for (int i = 0; i < incrementsPerWorker; i++)
                    {
                        inventory.RestockWithEnterScope(1);
                    }
                })
            };
            Task.WaitAll(restockTasks);
            Console.WriteLine($"[驗證 1] 4 條任務並行補貨完成：預期庫存 {expectedRestocked:N0}，實際庫存 {inventory.Stock:N0}。");

            // 2. 驗證臨界區內拋出例外時，EnterScope() 仍正確釋放鎖
            try
            {
                inventory.RestockWithEnterScope(-5);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"[驗證 2] 非法補貨捕捉到預期例外：{ex.ParamName}（鎖已自動釋放，IsLockHeldByCurrentThread={inventory.IsLockHeldByCurrentThread}）。");
            }

            // 3. 驗證 TryReserve 搭配 TryEnter(timeoutMs) 具備逾時保護，不無限阻塞
            using ManualResetEventSlim auditEntered = new ManualResetEventSlim(false);
            Task auditTask = Task.Run(() => inventory.RunSlowInventoryAudit(holdMs: 180, onEntered: () => auditEntered.Set()));

            auditEntered.Wait();
            bool fastFail = inventory.TryReserve(10, timeoutMs: 30);
            Console.WriteLine($"[驗證 3A] 盤點持有鎖期間 TryReserve(10, timeoutMs: 30) 結果：{fastFail}（預期 False，逾時快速放棄）");

            bool reservedAfterAudit = inventory.TryReserve(10, timeoutMs: 400);
            auditTask.Wait();
            Console.WriteLine($"[驗證 3B] 盤點釋放後 TryReserve(10, timeoutMs: 400) 結果：{reservedAfterAudit}（預期 True），最新庫存：{inventory.Stock:N0}（預期 {expectedRestocked - 10:N0}）。");
            Console.WriteLine("（必然成立：補貨後庫存精準為 200,000，例外後不鎖死，盤點期間逾時回傳 False，盤點結束後成功扣減 10，最終庫存精準為 199,990。）");
        }

        private sealed class ManualMonitorProcessor
        {
            private readonly object _locker = new object();
            public int SuccessCount { get; private set; }

            public void Process(int requestId, bool shouldFail)
            {
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(_locker, ref lockTaken);

                    if (shouldFail)
                    {
                        throw new InvalidOperationException($"請求 #{requestId} 驗證失敗，於臨界區內中止！");
                    }

                    SuccessCount++;
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{Environment.CurrentManagedThreadId:D2} 成功進入臨界區（Monitor.IsEntered={Monitor.IsEntered(_locker)}），累計成功 {SuccessCount} 筆。");
                }
                finally
                {
                    if (lockTaken)
                    {
                        Monitor.Exit(_locker);
                    }
                }
            }
        }

        private sealed class TraditionalLockProcessor
        {
            private readonly object _locker = new object();
            public int SuccessCount { get; private set; }

            public void Process(int requestId, bool shouldFail)
            {
                lock (_locker)
                {
                    if (shouldFail)
                    {
                        throw new InvalidOperationException($"請求 #{requestId} 驗證失敗，於臨界區內中止！");
                    }

                    SuccessCount++;
                    Console.WriteLine($"  [請求 #{requestId}] Thread #{Environment.CurrentManagedThreadId:D2} 成功進入臨界區（Monitor.IsEntered={Monitor.IsEntered(_locker)}），累計成功 {SuccessCount} 筆。");
                }
            }
        }

        private sealed class ModernLockCounter
        {
            // .NET 9+ / .NET 10 專用鎖型別：保持明確型別 System.Threading.Lock，切勿轉型成 object
            private readonly Lock _lock = new();
            public int Count { get; private set; }
            public bool ObservedHeldInsideLock { get; private set; }

            public void IncrementWithLockStatement(int times)
            {
                for (int i = 0; i < times; i++)
                {
                    // C# 13+ 偵測目標為 System.Threading.Lock，編譯展開為 using (_lock.EnterScope())
                    lock (_lock)
                    {
                        Count++;
                        if (i == 0)
                        {
                            ObservedHeldInsideLock = _lock.IsHeldByCurrentThread;
                        }
                    }
                }
            }

            public void IncrementWithEnterScope(int times)
            {
                for (int i = 0; i < times; i++)
                {
                    using (_lock.EnterScope())
                    {
                        Count++;
                    }
                }
            }

            public void FailInsideEnterScope()
            {
                using (_lock.EnterScope())
                {
                    throw new InvalidOperationException("模擬 EnterScope 臨界區內發生例外！");
                }
            }

            public bool IsLockHeldNow() => _lock.IsHeldByCurrentThread;
        }

        private sealed class ModernInventoryService
        {
            private readonly Lock _lock = new();
            public int Stock { get; private set; }
            public bool IsLockHeldByCurrentThread => _lock.IsHeldByCurrentThread;

            public void RestockWithLockStatement(int amount)
            {
                lock (_lock)
                {
                    if (amount <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(amount), "補貨數量必須大於 0。");
                    }

                    Stock += amount;
                }
            }

            public void RestockWithEnterScope(int amount)
            {
                using (_lock.EnterScope())
                {
                    if (amount <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(amount), "補貨數量必須大於 0。");
                    }

                    Stock += amount;
                }
            }

            public bool TryReserve(int amount, int timeoutMs)
            {
                if (!_lock.TryEnter(timeoutMs))
                {
                    return false;
                }

                try
                {
                    if (amount <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(amount), "扣減數量必須大於 0。");
                    }

                    if (Stock < amount)
                    {
                        return false;
                    }

                    Stock -= amount;
                    return true;
                }
                finally
                {
                    _lock.Exit();
                }
            }

            public void RunSlowInventoryAudit(int holdMs, Action onEntered)
            {
                using (_lock.EnterScope())
                {
                    onEntered();
                    Thread.Sleep(holdMs);
                }
            }
        }
    }
}
