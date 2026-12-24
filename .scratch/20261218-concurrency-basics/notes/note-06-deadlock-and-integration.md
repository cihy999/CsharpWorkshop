# 課堂筆記 06: 怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？

## 課堂練習的回答

### 01 / 臨界區要短：只鎖共享狀態，別把耗時工作搬進鎖裡

小測驗 1：四條並行任務都需要「先組裝耗時 60 ms 的報表文字（僅用區域變數），再把完成計數加 1」，哪種加鎖範圍最合理？

答：在鎖外並行組裝 60 ms 報表，只在計數加 1 時短暫進入鎖。

### 02 / 巢狀鎖 Deadlock 與「全域一致加鎖順序」解法

小測驗 2：Transfer(from, to) 必須同時鎖定兩個帳戶的私有鎖，下列哪一種設計能從根源避免雙向轉帳發生 Deadlock？

答：先依兩帳戶的唯一 Id 由小到大排序，所有執行緒都依同順序加鎖。

### 03 / 規則預告：為什麼不能在 lock 內使用 await？（CS1996）

小測驗 3：為什麼 C# 編譯器會以錯誤 CS1996 禁止在 lock 區塊內使用 await？後續課程會用哪個工具處理跨 await 互斥？

答：因為 lock 綁定取得鎖的實體執行緒而 await 可能換執行緒，跨 await 應改用。

### 04 / 綜合診斷預測與實際執行觀察

1. `for (int i = 0; i < 6; i++) tasks[i] = Task.Run(() => Claim(i));`：C（迴圈閉包捕獲變數）
2. `lock (from.SyncLock) { lock (to.SyncLock) { Move(from, to); } }`（未依 Id 排序）：D（相反鎖序 Deadlock 風險）
3. `lock (_lock) { await SaveToDatabaseAsync(); }`：A（lock 內 await 觸發 CS1996）
4. `lock (_lock) { Thread.Sleep(200); _count++; }`（Thread.Sleep(200) 不碰共享狀態）：L（臨界區過長把耗時工作包進鎖內）

### 05 / 綜合修改練習與解釋題

```csharp
for (int i = 0; i < transactionCount; i++)
{
    bool aliceToBob = i % 2 == 0;
    ExerciseWallet from = aliceToBob ? alice : bob;
    ExerciseWallet to = aliceToBob ? bob : alice;

    // 解除地雷 1：迴圈捕獲變數
    // 迴圈內建立區域變數（例如 int txId = i;），並改用 txId 判斷方向與傳入 ExecuteTransfer。
    int txId = i;
    tasks[i] = Task.Run(() => hub.ExecuteTransfer(txId, from, to, amount: 100));
}

public void ExecuteTransfer(int txId, ExerciseWallet from, ExerciseWallet to, int amount)
{
    // 解除地雷 2：相反加鎖順序造成 Deadlock
    // 先處理 from.Id == to.Id 直接 return，
    // 再依 Id 由小到大決定 first 與 second，改為先鎖 first.SyncLock、再鎖 second.SyncLock。

    if (from.Id == to.Id)
        return;

    ExerciseWallet first = from.Id < to.Id ? from : to;
    ExerciseWallet second = from.Id < to.Id ? to : from;

    // 解除地雷 3：臨界區過長
    // 把不碰共享狀態的收據字串組裝與 Console.WriteLine 移到鎖外。
    string receipt = $"Tx #{txId} ({from.Name} -> {to.Name}, {amount})";

    lock (first.SyncLock)
    {
        Thread.Sleep(20); // 刻意放大重疊視窗，方便觀察 Deadlock；修好後可保留或移除
        lock (to.SyncLock)
        {
            if (from.Balance >= amount)
            {
                from.WithdrawUnsafe(amount);
                to.DepositUnsafe(amount);
            }
        }
    }

    // 解除地雷 4：改用私有 Lock _statsLock，且不要巢狀包在帳戶鎖裡面
    lock (_statsLock)
    {
        CompletedTransfers++;
        _processedTxIds.Add(txId);
    }  

    Console.WriteLine($"  [完成] Thread #{Environment.CurrentManagedThreadId:D2} {receipt}");
}

public int[] GetSortedProcessedTxIds()
{
    // 解除地雷 4：同步改用 _statsLock
    lock (_statsLock)
    {
        int[] copy = _processedTxIds.ToArray();
        Array.Sort(copy);
        return copy;
    }
}
```

---

雙鎖 Deadlock 為什麼會發生？「依固定 Id 排序後加鎖」為什麼能從根源解決它？

答：只要鎖的順序可能不一樣就會發生。固定 Id 排序後等於是固定順序，就不會因為有執行緒先鎖 A 再鎖 B，同時也有執行緒先鎖 B 再鎖 A，大家都是先鎖 A 再鎖 B，就不會發生 Deadlock。

---

為什麼 C# 編譯器以 CS1996 禁止在 lock 區塊內使用 await？若遇到需要等待非同步 I/O 的流程，有哪兩種正確處理方向？

答：

`await` 會在等待期間歸還目前執行緒，等非同步工作完成後，後續程式碼可能由執行緒池的另一條執行緒接手繼續執行，而 `lock` 是綁定取得它的那一條執行緒，這會有衝突。

```csharp
// 正確拆法 1：把非同步 I/O 移到鎖外，只把記憶體狀態更新留在鎖內
string payload = await FetchDataAsync();
lock (_lock)
{
    _cache = payload;
}

// 正確拆法 2：改用 SemaphoreSlim
```
