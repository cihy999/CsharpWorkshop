---
title: List 基礎與走訪
tags: [C#, Collections, List, .NET10]
---

# List 基礎與走訪

`List<T>` 是動態長度的泛型清單，用來保存多個同型別元素，支援尾端新增、依索引讀寫與順序走訪。

## 核心操作速查

```csharp
List<int> numbers = new List<int> { 10, 20, 30 };

numbers.Add(40);        // 尾端新增 → 10, 20, 30, 40
int first = numbers[0]; // 讀取索引 0 → 10
numbers[1] = 25;        // 改寫索引 1 → 10, 25, 30, 40

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

| 操作 | 用途 | 注意事項 |
|---|---|---|
| `new List<int> { 10, 20, 30 }` | 建立清單並加入初始元素 | 集合初始設定式語法糖，編譯器會展開為依序呼叫 `Add` |
| `numbers.Add(40)` | 在尾端新增元素 | 會增加 `Count` |
| `numbers[i]` | 依 0 起算的索引讀取或改寫 | 只替換既有位置，不會新增元素 |
| `foreach (int n in numbers)` | 逐一走訪元素 | 只讀取，不會從清單移除元素 |

### 集合初始設定式（Collection Initializer）

`new List<int> { 10, 20, 30 }` 是語法糖，`List<T>` 並沒有接收 `{ ... }` 的特殊建構函式。編譯器會將其展開為先建立空清單，再依序呼叫 `Add`：

```csharp
// new List<int> { 10, 20, 30 } 在編譯上等價於：
List<int> temp = new List<int>();
temp.Add(10);
temp.Add(20);
temp.Add(30);
List<int> numbers = temp;
```

- **適用條件**：任何實作 `IEnumerable` 且具有可存取 `Add` 方法的型別（如 `List<T>`、`HashSet<T>`、`Dictionary<TKey, TValue>`）皆可使用此語法。
- **執行行為**：與手動依序呼叫 `Add` 相同（容量不足時同樣會擴充；中途拋出例外則初始化中斷）。

## 走訪（Traverse）：`for` 與 `foreach` 的選擇

**走訪（Traverse）**是依序查看資料結構中的每一個元素。走訪本身只是讀取，不會把元素取走。

| 需求 | 建議寫法 | 原因 |
|---|---|---|
| 只需依序讀取每個元素 | `foreach` | 不必維護索引變數與邊界條件，且適用於沒有索引的序列（如 `IEnumerable<T>`、`yield`） |
| 需要索引值、跳步、反向走訪或依索引改寫 | `for` | 可自由控制迴圈如何前進 |

```csharp
// 需要控制索引步長（索引 0、2、4……）時用 for
for (int i = 0; i < numbers.Count; i += 2)
{
    Console.WriteLine(numbers[i]);
}

// 只需逐一讀取每個元素時用 foreach
foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

## 限制與常見陷阱

- **索引越界**：有效索引範圍為 `0` 到 `Count - 1`。對 3 個元素的清單讀取 `numbers[3]`，或對空清單讀取 `numbers[0]`，皆會擲出 `ArgumentOutOfRangeException`，不會自動擴充元素。
- **走訪期間修改集合**：在 `foreach` 走訪 `List<T>` 的過程中新增或移除元素，下一次推進列舉器會擲出 `InvalidOperationException`。

## 對應範例

可於 [YieldTutorial](../../../samples/collections/YieldTutorial/) 執行：

```powershell
dotnet run --project samples/collections/YieldTutorial -- 01
```

## 來源

- [Microsoft Learn：List&lt;T&gt; 類別（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0)
- [Microsoft Learn：List&lt;T&gt;.Add（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.add?view=net-10.0)
- [Microsoft Learn：List&lt;T&gt;.Item 索引子（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.item?view=net-10.0)
- [Microsoft Learn：iteration statements（for / foreach）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements#the-foreach-statement)
- [Microsoft Learn：Object and Collection Initializers](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers#collection-initializers)
