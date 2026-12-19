# 課堂筆記 04: 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？

## 課堂練習的回答

### 02 / 實例鎖 vs 靜態鎖，以及為什麼一定要 readonly

小測驗 1：SafeTransaction 使用實例鎖 `private readonly object _instanceLock`。當執行緒 A 呼叫 `orderA.Transfer()`、同時執行緒 B 呼叫 `orderB.Transfer()`（兩個不同實例）時，會發生什麼事？

答：兩者各鎖自己的實例鎖，可平行處理且互不阻塞。

---

小測驗 2：為什麼宣告私有鎖物件時，強烈建議加上 readonly 修飾詞？

答：防止中途重新指派新物件，導致執行緒鎖不同目標。

### 03 / 鎖定物件三大反模式：為什麼不能鎖 this、typeof 或字串？

小測驗 3：類別 A 寫了 lock ("sync-key")，毫無關聯的類別 B 也寫了 lock ("sync-key")，為什麼兩邊會意外互相卡住？

答：因為相同字串常值受字串留用池共用，實際鎖同一物件。

### 04 / 先預測與診斷，再執行觀察

| 情境 | 模式 |
| --- | --- |
| 護單一 BankAccount 實例自己的 Balance 餘額欄位 | I 實例鎖 |
| 保護跨所有 BankAccount 實例累加的 static int TotalTransferCount | S 靜態鎖 |
| 在類別方法內寫 lock (this) 來保護實例的 IsDone 旗標 | X 要改寫為實例鎖 |
| 在類別方法內寫 lock ("account-sync") 來保護靜態快取字典 | X要改寫為靜態鎖 |

### 05 / 修改練習與解釋題

```csharp
private sealed class SafeRewardVault
{
    private readonly object _instanceLock = new object();
    private static readonly object s_totalLock = new object();
    private static int s_totalClaimedCount;
    public bool IsClaimed { get; private set; }
    public int ClaimedCount { get; private set; }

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
```

---

為什麼 `lock (this)`、`lock (typeof(MyClass))` 與 `lock ("my-lock")` 都能通過編譯，卻都被官方列為反模式？它們共同的根本問題是什麼？

答：因為這些物件是公開的，外部可以取得，就形成共用機會，就容易被外部或其他模組意外阻塞（效能卡頓），嚴重時甚至演變成 Deadlock（死結）。

> 講師補充：
> 三者各自為何會共用：this 是呼叫端持有參考、typeof(...) 是行程全域單例的 Type 物件、字串常值則是因 CLR 字串留用池（String Intern Pool）讓不同類別寫相同字串指向同一個記憶體實例。

---

如果一個類別同時有「實例欄位 `IsClaimed`」與「靜態欄位 `s_totalClaimedCount`」，為什麼建議分別使用實例鎖與靜態鎖，而且兩把鎖都必須加上 `readonly`？

答：

1. 實例欄位只需要同一個實例的處理限制為單一執行緒，並不需要鎖住自己的同類實例，所以使用實例鎖。
2. 靜態欄位需要鎖住自己的同類實例處理，所以使用靜態鎖。
3. `readonly` 防止中途重新指派新物件，導致執行緒鎖不同目標，又變成競態。

> 講師補充：
> 順帶一記，如果誤拿實例鎖去保護 `static` 欄位，本質上跟少了 `readonly` 被換參考一樣，都是因為不同執行緒「鎖到不同物件」而讓互斥失效。
