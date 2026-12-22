# 課堂筆記 05: `lock` 底層在做什麼？`.NET 9/10` 的新 `Lock` 型別差在哪？

## 課堂練習的回答

### 01 / 傳統 `lock (object)` 底層：`Monitor.Enter(..., ref lockTaken)` 與 `try/finally`

小測驗 1：C# 4+ 編譯器為何將 `Monitor.Enter(locker, ref lockTaken)` 放進 `try` 區塊內，並在 `finally` 檢查 `if (lockTaken)`？

答：確保取得鎖才於 finally 釋放，同時避免鎖洩漏與誤釋放。

### 02 / .NET 9 / .NET 10 新作法：System.Threading.Lock 與 EnterScope()

小測驗 2：在 .NET 10（C# 13+）中，當欄位宣告為 private readonly Lock _lock = new(); 並撰寫 lock (_lock) { ... } 時，編譯器會展開成什麼機制？

答：展開為 using (_lock.EnterScope()) 並由 Lock.Scope.Dispose() 釋放。

### 03 / 重大陷阱 CS9216 與新舊專案選用建議

小測驗 3：若將 System.Threading.Lock 實例轉型成 object 再寫 lock ((object)_lock)，會發生什麼問題？

答：觸發 CS9216 警告並退回 Monitor，與原 Lock 機制互不互斥。

### 04 / 先預測與診斷，再執行觀察

1. `private readonly object _obj = new();` 搭配 `lock (_obj) { ... }`：M
2. `private readonly Lock _lock = new();` 搭配 `lock (_lock) { ... }`：L
3. `private readonly Lock _lock = new();` 搭配 `using (_lock.EnterScope()) { ... }`：L
4. `object _obj = new Lock();` 搭配 `lock (_obj) { ... }`：W

### 05 / 修改練習與解釋題

```csharp
public class ExerciseInventoryService
{
    private readonly Lock _lock = new();
    public int Stock { get; private set; }

    public void RestockWithLockStatement(int amount)
    {
        lock (_lock)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Stock += amount;
        }
    }

    public void RestockWithEnterScope(int amount)
    {
        using (_lock.EnterScope())
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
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
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (Stock < amount) return false;
            Stock -= amount;
            return true;
        }
        finally
        {
            _lock.Exit();
        }
    }
}
```

---

為什麼 C# 4+ 要把 `Monitor.Enter(locker, ref lockTaken)` 放進 `try` 區塊內並用 `if (lockTaken)` 保護 `Monitor.Exit`？這同時解決了哪兩種問題？

答：

把 `Monitor.Enter(locker, ref lockTaken)` 放進 `try` 區塊內是防止過程中出現例外而導致鎖住的狀態未解除。

`if (lockTaken)` 避免錯誤釋放。

---

在 .NET 9 / .NET 10 專案中，`System.Threading.Lock` 與傳統 `object` 鎖在編譯展開、底層機制與安全性（含 CS9216）上有什麼差異？實務上何時選用哪一種？

答：

宣告 `private readonly Lock _lock = new();` 時，使用專屬的 `Lock` 類別，而不是通用基礎類別 `object`，型別比較安全、明確。

`lock (_lock)` 會自動展開成 `using (_lock.EnterScope())`，當離開 using 區塊後會自動觸發 `Lock.Scope.Dispose()` 釋放。

如果嘗試 `object _obj = new Lock();` 搭配 `lock (_obj) { ... }` 會遇到 CS9216 的警告，並改用傳統的 Monitor。

實務上都選擇使用 `System.Threading.Lock`，除非 .NET 版本不支援。
