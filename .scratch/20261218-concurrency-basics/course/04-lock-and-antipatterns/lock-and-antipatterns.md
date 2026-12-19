# 單元 04：怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？

> 互動短課程入口：[0001-lock-and-antipatterns.html](lessons/0001-lock-and-antipatterns.html) ｜ 速查頁：[lock-and-antipatterns.html](reference/lock-and-antipatterns.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

我們在單元 03 已經劃定好 `Transaction.Transfer()` 的臨界區段邊界（「檢查 `IsDone` → 執行轉帳 → 設為 `true`」）。現在要正式加上互斥保護：該怎麼用 `lock` 讓多條執行緒排隊進出、確保轉帳只發生一次？而 `lock (...)` 括號裡面的「鎖定物件」該怎麼宣告，為什麼不能圖方便直接寫 `lock (this)`、`lock (typeof(...))` 或 `lock ("my-lock")`？

## 一句話先講結論

使用 `lock` 陳述式提供**獨佔鎖定（Exclusive Locking）**，就能讓同一時間只允許一條執行緒進入臨界區段、其餘執行緒排隊等待；而 `lock` 的核心安全原則是**「永遠只鎖定類別內部專用的私有 `readonly` 物件參考」**——依保護對象選擇實例鎖（`private readonly object`）或靜態鎖（`private static readonly object`），絕不鎖定任何外部可能取得的公開參考（`this`、`typeof(...)`、字串常值）。

## 1. 獨佔鎖定（Exclusive Locking）與非獨佔鎖定的定位

依 Microsoft Learn〈Overview of Synchronization Primitives〉，同步原語依允許同時存取的執行緒數量，大致可分為兩類：

| 鎖定分類 | 同時允許進入數 | 常見 .NET 原語 | 本課程定位 |
|---|---|---|---|
| **獨佔鎖定（Exclusive Locking）** | **最多 1 條執行緒** | `lock`（底層為 `Monitor`；`.NET 9+` 另支援 `System.Threading.Lock`）、`Mutex`、`SpinLock` | **本單元與單元 05 主線**：保護共享寫入的臨界區段 |
| **非獨佔鎖定（Non-exclusive Locking）** | **可允許指定數量或多讀單寫** | `SemaphoreSlim`、`Semaphore`、`ReaderWriterLockSlim` | 後續進階課程（用於限制並行上限或讀多寫少情境） |

對單元 03 的計數器與轉帳案例來說，我們需要的是最直接的「一次只放一條執行緒進去」——也就是**獨佔鎖定 `lock`**。

## 2. 用 `lock` 修正單元 03 的轉帳與計數器案例

把單元 03 劃好的臨界區段放進 `lock (_instanceLock)` 後：

```csharp
private readonly object _instanceLock = new object();
public bool IsDone { get; private set; }

public void Transfer(int requestId)
{
    lock (_instanceLock) // 獨佔鎖定起點：一次只允許一條執行緒進入
    {
        if (!IsDone)
        {
            Thread.Sleep(50); // 即使在鎖內耗時或遭上下文切換，其他執行緒也無法進入
            ActualTransferCount++;
            IsDone = true;
        }
    } // 獨佔鎖定終點：離開區塊時自動釋放鎖，喚醒排隊中的下一條執行緒
}
```

加鎖後的執行時序變成：

1. **第一條搶到鎖的執行緒**：進入 `lock` 區塊，讀到 `IsDone == false`，完成轉帳並寫回 `IsDone = true`，離開 `lock` 釋放鎖。
2. **其他同時呼叫的執行緒**：在 `lock (_instanceLock)` 門口排隊等待；直到第一條執行緒釋放鎖後才依序進入，此時讀到的 `IsDone` 已經是 `true`，自動略過重複轉帳。
3. **計數器同樣有效**：把 `sharedCount++` 放進 `lock (counterLock)` 後，「讀取 → 加一 → 寫回」不會再被其他執行緒交錯打斷，4 條任務各累加 100,000 次必精準得到 `400,000`（遺失更新 `0` 次）。

> **版本預告**：本單元先以跨版本通用的 `private readonly object` 建立正確觀念；`.NET 9 / .NET 10` 引入了專用的 `System.Threading.Lock` 型別，單元 05 會深入剖析 `lock` 底層的 `Monitor` 與新 `Lock` 型別的差異。

## 3. 鎖定物件的生命週期與範圍：實例鎖 vs 靜態鎖與 `readonly`

宣告鎖物件時，先問自己一個問題：**「我要保護的共享狀態，是屬於單一物件實例，還是整個型別共用的靜態狀態？」**

| 鎖物件宣告 | 保護對象 | 多實例行為 |
|---|---|---|
| `private readonly object _instanceLock = new object();`（**實例鎖**） | 單一實例的欄位／屬性（如某筆訂單的 `IsDone`、某個帳戶的 `Balance`） | `orderA` 與 `orderB` 各有一把獨立的鎖，兩筆不同訂單可同時並行處理，**互不阻塞**。 |
| `private static readonly object s_globalLock = new object();`（**靜態鎖**） | 整個型別共用的 `static` 欄位（如全站總轉帳筆數 `s_globalTransferCount`） | 全行程對該型別共用同一把鎖，確保不同實例同時更新靜態欄位時仍互斥。 |

### 為什麼鎖物件一定要加上 `readonly`？

`lock` 鎖定的是「**當下參考指向的那個物件實例**」，而不是變數名稱本身。如果欄位沒有 `readonly`，程式中途不小心寫了 `_locker = new object();` 換掉參考：

- 執行緒 A 鎖著**舊物件**還沒離開臨界區段；
- 執行緒 B 卻去鎖**新物件**並直接衝進臨界區段！
- 結果兩條執行緒鎖了兩把不同的鎖，互斥保護瞬間失效。加上 `readonly` 讓編譯器保證鎖參考建立後永不更換。

## 4. 鎖定物件的三大反模式（全部都有同一個致命傷）

依 Microsoft Learn〈`lock` statement〉與〈Managed Threading Best Practices〉，以下三種寫法雖然能通過編譯，但全部都是危險反模式，**共通致命傷都是「鎖定物件暴露給外部程式碼，無法隔絕干擾」**：

| 反模式 | 為什麼危險？ | 可能後果 |
|---|---|---|
| **`lock (this)`** | 類別實例本身是公開的；外部呼叫端只要持有你的物件參考，也能對它寫 `lock (myObj)`。 | 外部鎖定直接卡住內部方法（本單元示範 3B 實測），若雙方再互相等待另一資源就會爆發 **Deadlock（死結）**。 |
| **`lock (typeof(MyClass))`** | `typeof(...)` 取得的是整個行程中共用的單一 `Type` 物件（任何外部程式或第三方套件透過 `typeof` 或反射都拿得到同一個參考）。 | 不同模組意外共用同一把全域鎖，造成難以追蹤的效能卡頓或死結。 |
| **`lock ("my-lock")`** | 受 .NET **字串留用池（String Intern Pool）** 影響，相同內容的字串常值在整個行程中會指向記憶體裡的**同一個 `string` 實例**（依 Microsoft Learn〈`String.Intern`〉）。 | 兩個毫無關聯的類別只要碰巧寫了相同的字串常值（如 `"my-lock"`），實際上就在搶同一把鎖！ |

## 5. 實際執行觀察

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 04
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 04
```

觀察輸出時，請對照：

- **必然成立（不變量）**：
  - 示範 1A：加鎖後計數器實測必精準等於 `400,000`（遺失更新 `0` 次）。
  - 示範 1B：連續 3 輪轉帳，每一輪必精準只轉帳 `1` 次（`NT$1,000`）且最終 `IsDone = True`。
  - 示範 2：`orderA` 與 `orderB` 各自轉帳 `1` 次，全站靜態總筆數必為 `2`。
  - 示範 3：`object.ReferenceEquals(ModuleAlpha.LockKey, ModuleBeta.LockKey)` 與 `object.ReferenceEquals(typeof(SafeTransaction), typeof(SafeTransaction))` 皆必為 `True`；`lock(this)` 示範中內部 `Deposit(100)` 必被迫等待外部鎖釋放（耗時接近或超過 `250 ms`）。
- **非決定性觀察**：
  - 示範 1B 每一輪由哪個 `請求 #` 與 `Thread #` 最先搶到鎖、其餘請求排隊的順序每次可能不同，但無論誰先搶到，轉帳次數永遠都是 `1`。

## 6. 修改練習與檢核

請開啟互動短課程 [0001-lock-and-antipatterns.html](lessons/0001-lock-and-antipatterns.html#change) 完成反模式診斷、實例鎖 vs 靜態鎖判斷、解釋題與修改練習；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 04-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- `lock` 底層如何展開為 `Monitor.Enter(locker, ref lockTaken)` 與 `try/finally`，以及 `.NET 9 / .NET 10` 新型別 `System.Threading.Lock` 的差異：將於**單元 05**完整展開。
- 巢狀多把鎖為何會引發 Deadlock 與固定加鎖順序解法：將於**單元 06**透過具逾時保護的安全示範拆解。
