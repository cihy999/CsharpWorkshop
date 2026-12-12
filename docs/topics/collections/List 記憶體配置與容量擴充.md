---
title: List 記憶體配置與容量擴充
tags: [C#, Collections, List, Memory, .NET10]
---

# List 記憶體配置與容量擴充

本篇為「List 基礎與走訪」的補充閱讀，說明 `List<int>` 在記憶體中的基本結構、`Count` 與 `Capacity` 的差別、容量擴充成本，以及預留容量時的注意事項。

## 概念說明：`List<int>` 的記憶體關係

建立一個整數清單：

```csharp
List<int> numbers = new List<int> { 10, 20, 30 };
```

這行程式可以理解成：**建立一個 `List<int>` 物件，由它管理一個內部的 `int[]` 陣列，整數值實際存放在這個陣列裡。**

變數 `numbers` 存放的是對 `List<int>` 物件的參考；`List<int>` 物件內部則保存目前元素數量與內部陣列的參考：

```text
numbers（參考）
    │
    ▼
List<int> 物件
    ├─ Count：3（目前實際元素數量）
    └─ 內部陣列的參考
              │
              ▼
           int[] 陣列（Capacity：4，此初始容量為 .NET 10 實作細節）
           ┌────┬────┬────┬────┐
索引       │ 0  │ 1  │ 2  │ 3  │
           ├────┼────┼────┼────┤
值         │ 10 │ 20 │ 30 │ 0  │
           └────┴────┴────┴────┘
                          ↑
                       尚未使用
```

集合初始設定式 `{ 10, 20, 30 }` 會由編譯器轉換為依序呼叫 `Add`。[官方：集合初始設定式](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers#collection-initializers)。

## `Count` 與 `Capacity`

`List<T>` 公開兩個容易混淆的數量屬性：

- **`Count`**（公開 API）：目前清單中實際包含的元素數量。[官方：List&lt;T&gt;.Count](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.count?view=net-10.0)。
- **`Capacity`**（公開 API）：目前內部資料結構在不重新配置的情況下，總共能容納的元素數量；規格保證 `Capacity >= Count`。[官方：List&lt;T&gt;.Capacity](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.capacity?view=net-10.0)。

```csharp
List<int> numbers = new List<int> { 10, 20, 30 };

Console.WriteLine(numbers.Count);    // 3：目前有 3 個元素
Console.WriteLine(numbers.Capacity); // .NET 10 實作下為 4：內部陣列目前可容納 4 個元素
```

## 容量不足時的擴充與 GC 回收

因為底層陣列的長度是固定的，當 `Add` 等操作讓元素數量將超過 `Capacity` 時，`List<T>` 會自動擴充容量：

1. 配置一個更大的新陣列。
2. 將舊陣列中的既有元素複製到新陣列。
3. 讓 `List<T>` 改為參考新陣列。

當 `List<T>` 改為參考新陣列後，**只要舊陣列不再被任何其他參考指向，就會成為不可達（unreachable）物件，具備由垃圾回收器（GC）回收的資格**（不保證立即釋放）。[官方：垃圾回收基本概念](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)。

因此，反覆觸發自動擴充會帶來三種成本：**配置新陣列、複製既有元素，以及後續回收舊陣列的 GC 壓力**。

### 公開 API 行為與 .NET 10 實作細節的區分

- **公開 API 契約**：文件保證當新增元素導致 `Count` 超過 `Capacity` 時，會自動重新配置內部陣列並複製元素；但**不保證**固定的成長倍數或預設初始容量數字。
- **.NET 10 實作細節**（`dotnet/runtime` `v10.0.0` [List.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/List.cs)）：
  - 以無參數建構函式 `new List<int>()` 建立的空清單，起初共用靜態空陣列（`Capacity == 0`）。
  - 首次呼叫 `Add` 時，建立預設容量為 `4`（`DefaultCapacity = 4`）的陣列。
  - 後續容量不足時通常以兩倍成長：`0 → 4 → 8 → 16 → 32 …`（上限受 `Array.MaxLength` 限制）。

撰寫程式時應依賴公開契約，不要把特定版本的成長序列當成跨版本保證。

## 已知元素數量時：預留容量

如果事先知道（或能合理估計）大概會加入多少元素，可以在建立清單時指定初始容量：[官方：List&lt;T&gt;(Int32) 建構函式](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.-ctor?view=net-10.0#system-collections-generic-list-1-ctor(system-int32))。

```csharp
List<int> numbers = new List<int>(100);

Console.WriteLine(numbers.Count);    // 0：目前沒有元素
Console.WriteLine(numbers.Capacity); // 100：已預留 100 個 int 的空間
```

### 與「預先放入 100 個 0」的差異

- `new List<int>(100)` **只是預留內部陣列空間**，清單仍然是空的（`Count == 0`）。此時讀取 `numbers[0]` 會擲出 `ArgumentOutOfRangeException`，因為清單裡還沒有元素。
- 接著用 `Add` 依序加入最多 100 個元素時，不會因為容量不足而重新配置與複製陣列，可省去中間陣列的配置與垃圾產生。
- 相對地，若需要「已經存在 100 個值為 `0` 的元素」，陣列寫法是 `new int[100]`（長度為 100，每個元素預設為 `0`），或以 `Enumerable.Repeat(0, 100).ToList()` 建立包含 100 個 `0` 的清單。

### 預留容量不保證記憶體位址固定

預留容量減少的是「List 擴充時重新配置新陣列」，**並不代表該陣列在記憶體中的位址會永久固定**。在 .NET 的垃圾回收過程中，GC 於重定位（Relocating）與壓縮（Compacting）階段仍可能搬移存活物件以消除記憶體碎片，並自動更新指向這些物件的參考。[官方：垃圾回收階段（Marking / Relocating / Compacting）](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals#what-happens-during-a-garbage-collection)。

## 限制與相關概念

- **例外條件**：將 `Capacity` 設為小於目前 `Count`，或以負數呼叫 `new List<T>(capacity)`，皆會擲出 `ArgumentOutOfRangeException`。
- **建立後調整容量**：若清單已建立，可於批次新增前呼叫 `EnsureCapacity(int)` 確保最小容量，或於不再新增元素後呼叫 `TrimExcess()` 視門檻縮減多餘空間。[官方：EnsureCapacity](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.ensurecapacity?view=net-10.0)、[官方：TrimExcess](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.trimexcess?view=net-10.0)。
- **相關主題**（請由根目錄索引進入）：
  - List 基礎與走訪（單元 1）
  - yield 與 List 取捨與回合事實案例（單元 8）
  - 陣列

## 來源

- [Microsoft Learn：List&lt;T&gt; 類別（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0)
- [Microsoft Learn：List&lt;T&gt;.Capacity 屬性（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.capacity?view=net-10.0)
- [Microsoft Learn：List&lt;T&gt;(Int32) 建構函式（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.-ctor?view=net-10.0#system-collections-generic-list-1-ctor(system-int32))
- [Microsoft Learn：物件和集合初始設定式](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers#collection-initializers)
- [Microsoft Learn：垃圾回收基本概念](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
- [.NET 10 原始碼（dotnet/runtime v10.0.0）：List.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/List.cs)
