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

> 講師補充：
> 若未持鎖卻盲目呼叫 `Monitor.Exit`，CLR 會拋出 `SynchronizationLockException`；記住這個例外名稱，日後除錯會很有感。

---

在 .NET 9 / .NET 10 專案中，`System.Threading.Lock` 與傳統 `object` 鎖在編譯展開、底層機制與安全性（含 CS9216）上有什麼差異？實務上何時選用哪一種？

答：

宣告 `private readonly Lock _lock = new();` 時，使用專屬的 `Lock` 類別，而不是通用基礎類別 `object`，型別比較安全、明確。

`lock (_lock)` 會自動展開成 `using (_lock.EnterScope())`，當離開 using 區塊後會自動觸發 `Lock.Scope.Dispose()` 釋放。

如果嘗試 `object _obj = new Lock();` 搭配 `lock (_obj) { ... }` 會遇到 CS9216 的警告，並改用傳統的 Monitor。

實務上都選擇使用 `System.Threading.Lock`，除非 .NET 版本不支援。

> 講師補充：
>
> - 底層差異：System.Threading.Lock 不需佔用一般物件標頭的 SyncBlock，較輕量且內建 TryEnter、IsHeldByCurrentThread。
> - CS9216 最危險的後果：退回 Monitor 不只影響效能——如果同一支程式裡一邊寫 lock (_lock)、另一邊誤寫 lock ((object)_lock)，兩者鎖的是不同機制，彼此完全不會互斥。

## 補充：物件標頭、SyncBlock、新舊 Lock 作法的紀錄差異

### 1. 什麼是「物件標頭（Object Header）」？

在 C# 裡，每當你 `new` 一個 **class（參考型別）** 物件放在 Heap 上時，CLR 不只存你自己寫的欄位，還會在物件最前面多塞兩個**系統隱藏欄位**：

```text
Heap 上的一個物件實例：
+------------------------+------------------------+----------------------+
| Object Header（物件標頭）| TypeHandle（型別指標）   | 你的欄位資料（如 Stock） |
+------------------------+------------------------+----------------------+
         ↑
   系統管理用的小標籤
 （放鎖資訊、HashCode 等）
```

你可以把**物件標頭**想像成每個物件出貨時貼在額頭上的一小張**系統管理標籤**。因為每個 `object` 都有這張標籤，所以 C# 早期才做得到「**隨便拿任何一個 `object` 都能 `lock`**」。

---

### 2. 什麼是「SyncBlock（同步區塊）」？

物件標頭這張標籤空間非常小（只有幾個 bytes），平時沒加鎖時幾乎是空的。

當執行緒對這個物件執行傳統的 `lock (obj)`（底層是 `Monitor`）時：

1. **沒人搶鎖時**：CLR 會先把「目前持有鎖的執行緒 ID」直接塞進物件標頭裡（稱為 ThinLock，很輕量）。
2. **多人開始排隊搶鎖時**（或同時要存 `GetHashCode()` 等資訊）：小小一張標籤根本塞不下「誰正在等、重入了幾次」這麼多資料。
3. 這時 CLR 會去外部一張全域表格（SyncBlock Table）裡**另外配置一塊比較大的結構**，這塊專門紀錄鎖狀態與排隊執行緒的結構就叫做 **SyncBlock（同步區塊）**；然後物件標頭裡改存一個「編號」，指到那塊 SyncBlock：

```text
[物件標頭：SyncBlock #42]  ───▶  全域 SyncBlock Table [#42]
                                  ├─ 持有者執行緒
                                  ├─ 重入次數
                                  └─ 排隊等待中的執行緒清單
```

---

### 3. 跟 `.NET 9 / .NET 10` 的 `System.Threading.Lock` 有什麼關係？

看懂上面這張圖，就能一口氣理解兩個重點：

1. **為什麼 `System.Threading.Lock` 比較輕量高效？**
   `System.Threading.Lock` 專職當鎖，它**直接把鎖狀態與等待佇列放在 `Lock` 類別自己的欄位裡**，不需要再去動物件標頭，也不需要配置或查詢全域的 SyncBlock Table。
2. **為什麼 `lock ((object)_lock)` 跟 `lock (_lock)` 完全不會互斥？**
   - `lock (_lock)`：操作的是 **`Lock` 物件自己內部的鎖欄位**。
   - `lock ((object)_lock)`：退回 `Monitor`，去鎖的是這顆物件額頭上的 **Object Header / SyncBlock**。
   - 兩邊鎖的是**完全不同的兩套鎖結構**，所以才會互相視而不見！
