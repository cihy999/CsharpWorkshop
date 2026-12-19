# 課堂筆記 03: 為什麼多條執行緒同時改同一筆資料會出錯？

## 課堂練習的回答

### 01 / 純讀取通常安全，共享寫入才會引爆競態條件

小測驗 1：4 條執行緒各執行 10 萬次 sharedCount++，為什麼最後總數常小於 40 萬？

答：因為遞增拆成讀改寫三步，交錯寫回會互相覆蓋。

### 02 / Check-Then-Act 交錯：轉帳 IsDone 為什麼會重複扣款？

小測驗 2：Transaction.Transfer() 執行完後 IsDone 確實是 true，為什麼仍發生 3 次重複轉帳？

答：其他執行緒在設為 true 前已同時通過條件檢查。

### 03 / 界定臨界區段（Critical Section）的邊界

```csharp
public void Transfer(int requestId)
{
    // 臨界區段 Begin ~
    if (!IsDone)
    {
        Thread.Sleep(50);
        Console.WriteLine($"[請求 #{requestId}] 完成轉帳 NT${TransferAmount:N0}！");
        IsDone = true;
    }
    // 臨界區段 End
}
```

### 04 / 先預測與盤點，再執行觀察

#### 預測題 A（臨界區段邊界判斷）

針對 UnsafeTransaction.Transfer()，哪一個臨界區段範圍才能正確阻止重複轉帳？

答：從 if (!IsDone) 檢查一路包到 IsDone = true 為止。

#### 預測題 B（共享狀態盤點）

假設有一個「活動領獎」物件被多條執行緒同時呼叫，請依序判斷下列 4 個成員的存取型態：R（純讀取，通常安全）或 W（共享寫入，須納入臨界區段考量）：

| 成員 | 存取型態 |
| --- | --- |
| `public const int MaxBonus = 100;`（固定獎勵金額常數） | R |
| `public bool IsClaimed { get; set; }`（領獎完成旗標） | W |
| `public int RemainingStock { get; set; }`（剩餘獎品庫存，每次領取減 1） | W |
| `public string EventName { get; }`（建構子初始化後不再修改的活動名稱） | R |

### 05 / 修改練習與解釋題

```csharp
public static void RunExercise()
{
    Console.WriteLine("=== 單元 03 修改練習：調整參數重現 Check-Then-Act 競態條件並標示臨界區段 ===");

    const int clickCount = 4;
    const int processingDelayMs = 50;

    UnsafeTransaction transaction = new UnsafeTransaction(
        transferAmount: 500,
        processingDelayMs: processingDelayMs,
        maxRequests: clickCount);
    Task[] tasks = new Task[clickCount];

    Console.WriteLine($"實驗參數：並行請求數 = {clickCount}、模擬處理延遲 = {processingDelayMs} ms、唯讀單筆金額 = NT${transaction.TransferAmount:N0}");

    for (int i = 0; i < clickCount; i++)
    {
        int requestId = i + 1;
        tasks[i] = Task.Run(() => transaction.TransferWithPractice(requestId));
    }

    Task.WaitAll(tasks);

    int actualTransfers = transaction.ActualTransferCount;
    Console.WriteLine();
    Console.WriteLine($"實測結果：預期轉帳 1 次（NT${transaction.TransferAmount:N0}），實際轉帳 {actualTransfers} 次（共 NT${actualTransfers * transaction.TransferAmount:N0}），最終 IsDone = {transaction.IsDone}。");
}

private sealed class UnsafeTransaction
{
    public void TransferWithPractice(int requestId)
    {
        int tid = Environment.CurrentManagedThreadId;
        // 純讀取，實務上可以移到 // --- Critical Section Start --- 外面
        int amountSnapshot = TransferAmount;

        // --- Critical Section Start ---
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
            Console.WriteLine($"  [請求 #{requestId}] Thread #{tid:D2} 讀到 IsDone == true，略過重複轉帳。");
        }
        // --- Critical Section End ---
    }
}
```

> 講師補充：
>
> 1. `int amountSnapshot = TransferAmount;` 是純讀取，實務上可以移到 // --- Critical Section Start --- 外面，養成「**臨界區段只放必要範圍、越短越好**」的習慣。
> 2. 讀了一次 `IsDone` 存成 observedIsDone，之後的 `if (!IsDone)` 改成 `if (!observedIsDone)`，因為未加鎖時兩次讀取之間可能被別條執行緒改寫，造成「log 印出 IsDone=False 卻走進 else」的落差；改用 `if (!observedIsDone)` 後，就能避免觀測值與判斷值不一致。

---

為什麼上面那段程式在 `clickCount = 1`、`processingDelayMs = 0` 時測不出問題，卻不能代表它「執行緒安全」？

答：因為只有單一執行緒執行，不會有交錯行為。

> 講師補充：
> 可以順便記住「`processingDelayMs = 0` 即使開多執行緒，也可能只是交錯視窗太短剛好沒撞車——沒重現不等於執行緒安全」。

---

在 `TransferWithTrace` 中，為什麼 `TransferAmount` 不會因為多條執行緒同時存取而出錯，但 `IsDone` 卻會？臨界區段該從哪一行開始、到哪一行結束？

答：多條執行緒同時讀 `TransferAmount` 時，CPU 排程上仍會交錯執行，只是因為沒有人寫入，所以交錯不會造成資料衝突。但 `IsDone` 是共享寫入，會被修改，所以會有交錯行為。臨界區段該從 `if (!IsDone)` 檢查開始，到 `IsDone = true` 為止。
