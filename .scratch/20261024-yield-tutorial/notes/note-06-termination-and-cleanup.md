# 06-termination-and-cleanup 課堂筆記

## 課堂練習的回答

### 01 / 產生端怎麼結束：走到結尾 vs yield break

產生端在 try 裡執行 yield break 時，接著會發生什麼？

答：執行清理然後結束。

### 02 / 消費端怎麼停下：foreach 裡的 break

消費端在 foreach 裡執行 break 後，迭代器主體會？

答：只執行已進入的清理。

### 03 / 誰觸發了 finally？沒開始列舉又會怎樣？

取得列舉器但從未呼叫 MoveNext() 就離開 using，主體的 finally 會？

答：不會執行。

### 04 / 預測三種結束路徑

答：

```text
Open
A1
A2
Done
Clean
After
Open
B1
Clean
Open
C1
Clean
```

### 05 / 修改結束條件，看誰先停下

答：

1. 練習 A 與練習 B 各自拿到哪些數字？
   - 練習 A 拿到 1, 2
   - 練習 B 拿到 1, 2
2. finally 各執行幾次？
   - 練習 A 執行 1 次
   - 練習 B 執行 1 次
3. "[產生端] 從產出 2 之後繼續" 與 "[產生端] 遇到 n = 3，執行 yield break" 在哪一段會出現、哪一段不會出現？
   - 練習 A "[產生端] 從產出 2 之後繼續" 在第 3 次 MoveNext() **執行期間**出現；"[產生端] 遇到 n = 3，執行 yield break" 在第 3 次 MoveNext()、執行到 `if (n == stopAt)` 且判定為 true 時出現。
     - 流程是：呼叫第 3 次 `MoveNext()` → 從 `yield return 2;` 後面恢復執行（印出「從產出 2 之後繼續」）→ n 變 3 → 印出「遇到 n = 3，執行 `yield break`」→ 執行 `finally` → 第 3 次 MoveNext() 回傳 false。
   - 練習 B "[產生端] 從產出 2 之後繼續"、"[產生端] 遇到 n = 3，執行 yield break" 不會出現，因為 foreach 在第 2 次 MoveNext() 就結束了。

### 合上教材，用自己的話說

比較產生端的 yield break 與消費端 foreach 裡的 break：各自寫在哪裡、負責結束什麼？消費端 break 之後，迭代器裡還沒跑完的一般程式會繼續執行嗎？

答：

1. `yield break` 寫在**迭代器方法（產生端）內**，負責結束整個列舉過程。
2. 消費端 foreach 裡的 break 寫在 foreach 區塊內，負責結束當次走訪。
3. 消費端 `break` 之後，迭代器只執行已進入的清理區段（`finally`），剩餘一般程式不執行。

消費端在 foreach 中途 break 時沒有手寫 Dispose()，為什麼產生端已進入的 finally 仍會執行？如果改用手動呼叫 GetEnumerator() 列舉，或是取得了列舉器卻從未呼叫 MoveNext()，這兩點會有什麼不同？

答：

1. foreach 是結合 `using (IEnumerator<int> enumerator = ReadNumbers(0).GetEnumerator())` + `while (enumerator.MoveNext())`，因為離開 using 區塊時會自動呼叫 `Dispose()`，因此生產端會執行 finally 區塊的工作。
2. **改用手動 GetEnumerator() 列舉（有呼叫 MoveNext()，中途停下）**：少了 `foreach` 代勞，呼叫者必須自己負責用 `using` 或呼叫 `Dispose()`；如果手動列舉中途停下來卻忘了 `Dispose()`，產生端已進入的 finally 就不會被觸發。
3. **取得列舉器卻從未呼叫 MoveNext()**：就算有包 using（有呼叫 `Dispose()`），因為迭代器主體一行都還沒開始跑、根本還沒進入 `try` 區塊，所以 `Dispose()` 不會執行主體內的 `finally`。

## 補充：yield break 一定搭配 try-finally 嗎？

不需要。

> `yield break` 只是「由產生端提早結束這個序列」的陳述式，跟 `try`／`finally` 沒有綁定關係。

如果迭代器裡沒有需要釋放的資源，直接寫就好：

```csharp
static IEnumerable<int> TakePositive(int[] numbers)
{
    foreach (int n in numbers)
    {
        if (n <= 0)
        {
            yield break; // 不需要 try-finally，直接結束序列
        }

        yield return n;
    }
}
```

## 補充：沒有對迭代器呼叫  `Dispose()` 會怎麼樣？

真正的風險出現在**中途停下**的時候：

### 1. 中途停下（呼叫過 `MoveNext()`，且當時正暫停在 `try`／`using` 內的 `yield return`）

這是最危險的情況：**迭代器裡已進入的 `finally`（包含 `using` 區塊的釋放動作）永遠不會執行。**

- **垃圾回收器（GC）不會幫你呼叫 `Dispose()`，也不會跑迭代器裡的 `finally`。**
- 如果 `finally` 負責釋放鎖（例如 `SemaphoreSlim`）或還原狀態，這些收尾動作會直接蒸發，可能造成狀態殘留甚至死結。
- 如果迭代器裡用 `using` 開啟檔案（`StreamReader`）或資料庫連線，檔案控制代碼／連線不會在當下關閉，可能導致檔案持續被鎖定、連線池耗盡，只能被動等底層物件（若剛好有 finalizer）在某個不確定的時間點被 GC 回收。

### 2. 其他兩種狀態（比較不會出事，但不該依賴）

- **已經跑完（`MoveNext()` 已經回傳 `false`，不論是自然走完或遇到 `yield break`）**：在最後那次 `MoveNext()` 時，迭代器自己就已經離開 `try` 並跑完 `finally` 了，沒再呼叫 `Dispose()` 不會漏掉清理。
- **從未呼叫過 `MoveNext()`**：主體一行都沒執行、也沒進入 `try`，沒有資源被開啟。

### 實務原則

因為消費端通常**不知道（也不應該假設）**迭代器裡面有沒有開資源，所以記住一條簡單規則就好：

- 能用 `foreach` 就用 `foreach`（語言保證離開時自動呼叫 `Dispose()`）。
- 一旦手動呼叫 `GetEnumerator()`，一律搭配 `using`（例如 `using var e = seq.GetEnumerator();`），確保任何路徑離開都會呼叫 `Dispose()`。
