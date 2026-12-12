---
title: yield 運作與生命週期
tags: [C#, Collections, yield, Iterators, .NET10]
---

# yield 運作與生命週期

本篇整理 `yield return` 的暫停與繼續機制、延遲執行（Deferred Execution）時間線，以及 `yield break`、消費端 `break` 與 `Dispose`／`finally` 的清理行為。

## `return` 與 `yield return` 的差異

| 項目 | 一般方法（`return List<T>`） | 迭代器方法（`yield return`） |
|---|---|---|
| 執行時機 | 呼叫方法時立即執行完畢 | 呼叫時不執行主體，等第一次 `MoveNext()` 才開始 |
| 交出結果方式 | 全部算完、裝成集合後一次交出 | 每遇到一個 `yield return` 就交出一個元素並**暫停** |
| 區域變數與執行位置 | 方法結束即釋放 | 暫停時保留區域變數與位置，下次 `MoveNext()` 從暫停處繼續 |
| 語法限制 | 使用 `return` 回傳集合 | 迭代器區塊內**不能出現 `return` 陳述式**（編譯錯誤 `CS1622`） |

```csharp
private static IEnumerable<int> CountUp()
{
    int count = 0;

    count += 10;
    yield return count; // 交出 10 後暫停，保留 count = 10

    count += 10;
    yield return count; // 下次 MoveNext() 繼續，交出 20 後暫停

    count += 10;
    yield return count; // 下次 MoveNext() 繼續，交出 30 後暫停
}
```

## 延遲執行（Deferred Execution）時間線

呼叫回傳 `IEnumerable<T>` 的迭代器方法時，方法主體**一行都還沒執行**：

1. **呼叫方法**（`IEnumerable<int> seq = GetNumbers();`）：只回傳可列舉物件，**不執行主體**。
2. **呼叫 `GetEnumerator()`**：取得列舉器，**仍不執行主體**。
3. **第 1 次 `MoveNext()`**：才從方法開頭執行，直到第 1 個 `yield return`（或結束）暫停。
4. **後續 `MoveNext()`**：從上次暫停點繼續執行到下一個 `yield return` 或結尾。
5. **只建立序列但從未列舉**：方法主體完全不會執行。

> 參數驗證陷阱：若把 `if (arg == null) throw ...` 直接寫在迭代器方法內，例外會拖到第一次 `MoveNext()` 才擲出；若要呼叫當下就驗證，須拆成外層驗證方法 + 內層迭代器（或區域函式）。

## 序列結束、提前停止與清理

### 產生端結束 vs 消費端停止

| 方式 | 觸發端 | 行為 |
|---|---|---|
| 走到方法結尾 | 產生端 | 下一次 `MoveNext()` 回傳 `false`，序列正常結束 |
| `yield break;` | 產生端 | 依條件提前結束序列，下一次 `MoveNext()` 回傳 `false`（不可再產出後續元素） |
| `foreach` 內的 `break;` | 消費端 | 停止要求下一個元素，後續 `yield return` 不會執行；離開 `foreach` 時呼叫 `Dispose()` |

### 提前停止時的 `Dispose()` 與 `finally`

當迭代器內部使用 `try / finally`（或 `using`）管理資源時：

- **正常走完或 `yield break`**：離開 `try` 區塊時執行 `finally`。
- **消費端在 `foreach` 中提前 `break`**（或手動列舉搭配 `using`）：`foreach` 結束時呼叫 `enumerator.Dispose()`，觸發目前暫停位置外層的 `finally` 區塊完成清理。
- **未執行任何 `MoveNext()` 就 `Dispose()`**：因為從未進入 `try` 區塊，`finally` 不會執行。
- **手動列舉卻忘記 `Dispose()`**：若提前停止且未呼叫 `Dispose()`，迭代器停在 `try` 內，**`finally` 不會被執行**，可能造成資源洩漏。

```csharp
private static IEnumerable<int> ProduceWithCleanup()
{
    Console.WriteLine("開啟資源");
    try
    {
        yield return 10;
        yield return 20;
        yield return 30;
    }
    finally
    {
        Console.WriteLine("清理資源"); // foreach 提前 break 時會由 Dispose() 觸發
    }
}
```

## 對應範例

可於 [YieldTutorial](../../../samples/collections/YieldTutorial/) 執行：

```powershell
dotnet run --project samples/collections/YieldTutorial -- 04
dotnet run --project samples/collections/YieldTutorial -- 05
dotnet run --project samples/collections/YieldTutorial -- 06
```

## 來源

- [Microsoft Learn：yield 陳述式](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Microsoft Learn：Iterators（迭代器概念）](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators)
- [C# 語言規格：15.16 Iterators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#1516-iterators)
- [C# 語言規格：13.3 Blocks（iterator block 與 CS1622）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/statements#133-blocks)
