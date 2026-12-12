---
title: IEnumerable 與列舉器協定
tags: [C#, Collections, IEnumerable, IEnumerator, .NET10]
---

# IEnumerable 與列舉器協定

本篇整理 `List<T>` 與 `IEnumerable<T>` 的型別約定關係，以及 `foreach` 背後運作的列舉器協定（`GetEnumerator`、`MoveNext`、`Current`、`Dispose`）。

## 泛型與介面約定

- **泛型讀法**：`T` 是型別參數。`List<int>` 表示「元素型別為 `int` 的清單」，`IEnumerable<int>` 表示「可逐一取得 `int` 的序列」。
- **介面是能力約定**：實作介面的類別必須提供約定成員；介面本身不能直接 `new`。`List<T>` 實作了 `IEnumerable<T>`，因此可以交給 `IEnumerable<T>` 型別的變數或作為方法回傳值。

### 賦值不是複製，宣告型別決定可用成員

```csharp
List<int> list = new List<int> { 10, 20, 30 };
IEnumerable<int> sequence = list; // 指向同一個 List 物件，不是複製或快照

list.Add(40); // 透過 sequence 列舉時也會看到 40
```

`List<T>` 是參考型別，`object.ReferenceEquals(list, sequence)` 為 `True`。雖然底層是同一個物件，編譯器會依**宣告型別**檢查能直接呼叫的成員：

| 操作 | 透過 `List<int>` | 透過 `IEnumerable<int>` |
|---|---|---|
| `foreach (int n in ...)` | 可以 | 可以 |
| `.Add(50)` | 可以 | 編譯錯誤（`CS1061`） |
| `[0]` 索引 | 可以 | 編譯錯誤（`CS0021`） |
| `.Count` 屬性 | 可以 | 編譯錯誤（`CS0428`，與 LINQ `Count()` 同名） |
| 賦值給 `List<int>` | 本身即是 | 不能隱含轉換（`CS0266`） |

> `.Count()`（有括號）是 `System.Linq` 的擴充方法，不是 `IEnumerable<T>` 介面本身的成員。

### 方法回傳 `IEnumerable<T>` 的意義

```csharp
private static IEnumerable<int> GetNumbers(List<int> numbers)
{
    return numbers;
}
```

方法名稱前的型別即回傳型別。回傳 `IEnumerable<int>` 代表「只承諾呼叫端可以逐一走訪」，不把底層集合的修改能力（如 `Add`、索引改寫）暴露出去。

## `foreach` 背後的列舉器協定

`foreach` 運作時涉及兩個角色：

| 角色 | 介面 | 職責 |
|---|---|---|
| 可列舉序列 | `IEnumerable<T>` | 透過 `GetEnumerator()` 交出一個列舉器 |
| 列舉器（遊標） | `IEnumerator<T>` | 以 `MoveNext()` 推進、以 `Current` 讀取目前元素、結束時以 `Dispose()` 清理 |

手動操作列舉器的等價寫法：

```csharp
IEnumerable<int> numbers = new List<int> { 10, 20, 30 };

using (IEnumerator<int> enumerator = numbers.GetEnumerator())
{
    while (enumerator.MoveNext())
    {
        int number = enumerator.Current;
        Console.WriteLine(number);
    }
}
```

- **初始位置**：列舉器剛建立時位於**第一個元素之前**，必須先呼叫一次 `MoveNext()` 才能讀取第一個元素。
- **推進與結束**：`MoveNext()` 移到下一個元素；還有元素時回傳 `true`，超過結尾時回傳 `false`。之後再呼叫仍回傳 `false`。空序列第一次呼叫 `MoveNext()` 就直接回傳 `false`。
- **清理**：`IEnumerator<T>` 實作 `IDisposable`；`foreach` 離開時（包含正常結束、`break`、例外）會確保呼叫 `Dispose()`，手動列舉時應搭配 `using`（或 `try / finally`）。

## 限制與常見陷阱

- **`Current` 在未開始或已結束時是「未定義（undefined）」**：不要假設會拿到 `null` 或 `0`。以 .NET 10 實測，不同列舉器行為各異（例如 `List<int>` 的列舉器在未開始／結束後回傳 `default(int)` 即 `0`，而 `Array.CreateInstance` 取得之非泛型列舉器則直接擲出 `InvalidOperationException`）。只有在 `MoveNext()` 回傳 `true` 後才可讀取 `Current`。
- **`Reset()` 不可依賴**：`Reset()` 主要為 COM 互通保留，許多實作（包含 `yield` 迭代器）會擲出 `NotSupportedException`。要重頭列舉應重新呼叫 `GetEnumerator()`。

## 對應範例

可於 [YieldTutorial](../../../samples/collections/YieldTutorial/) 執行：

```powershell
dotnet run --project samples/collections/YieldTutorial -- 02
dotnet run --project samples/collections/YieldTutorial -- 03
```

## 來源

- [Microsoft Learn：泛型型別與方法](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics)
- [Microsoft Learn：介面](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [Microsoft Learn：IEnumerable&lt;T&gt;（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1?view=net-10.0)
- [Microsoft Learn：IEnumerator&lt;T&gt;（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1?view=net-10.0)
- [Microsoft Learn：IEnumerator.Current 備註（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerator.current?view=net-10.0#remarks)
- [Microsoft Learn：參考型別](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/reference-types)
