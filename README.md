# CsharpWorkshop

C#／.NET 個人知識庫，收錄概念速查筆記與可執行範例專案。可直接用 `Ctrl+F` 搜尋關鍵詞。

## 專案結構

```text
CsharpWorkshop/
├── README.md                  # 專案結構與主題查詢索引
├── AGENTS.md                  # 講師行為規範與 Git 規則
├── docs/
│   ├── topics/                # 依領域歸檔的正式知識文章
│   │   ├── csharp/            # 語法、型別、方法、物件、委派與事件
│   │   ├── dotnet/            # 編譯與執行階段機制
│   │   ├── collections/       # 陣列、集合、列舉器與迭代
│   │   └── design/            # 設計原則與設計模式
│   └── agents/                # 知識庫維護規則與 Agent 工作流程文件
├── samples/                   # 可執行範例專案（依領域分類）
│   ├── csharp/
│   ├── collections/
│   └── design/
└── .scratch/                  # 非 main 分支的課程教材、任務追蹤與個人筆記
```

## 主題索引

### C# 語言與型別

| 文章 | 關鍵詞 | 範例 |
|------|--------|------|
| [資料型別](<docs/topics/csharp/C%23筆記 - ch02 - 資料型別.md>) | 型別、轉型、字串、`enum`、`struct` | [型別](samples/csharp/Ch02_Types/)、[運算子](samples/csharp/Ch02_Operator/)、[字串](samples/csharp/Ch02_String/) |
| [控制台](<docs/topics/csharp/C%23筆記 - ch02 - 控制台.md>) | `Console`、格式化輸出、跳脫字元 | [控制台](samples/csharp/Ch02_ConsoleEx1/) |
| [流程控制](<docs/topics/csharp/C%23筆記 - ch03 - 流程控制.md>) | `if`/`else`、`switch`、`for`、`while` | [if/else](samples/csharp/Ch03_IfElse/)、[switch](samples/csharp/Ch03_Switch/)、[for](samples/csharp/Ch03_For/)、[while](samples/csharp/Ch03_While/) |
| [方法](<docs/topics/csharp/C%23筆記 - ch04 - 方法.md>) | 參數傳遞、`ref`/`out`/`in`、多載 | [方法](samples/csharp/Ch04_Method/) |
| [物件與類別](<docs/topics/csharp/C%23筆記 - ch06 - 物件與類別.md>) | `class`、屬性、建構函式、存取權限 | [類別](samples/csharp/Ch06_Class/) |
| [繼承、多型、介面](<docs/topics/csharp/C%23筆記 - ch07 - 繼承、多型、介面.md>) | 繼承、多型、抽象類別 | [繼承](samples/csharp/Ch07_Inherit/) |
| [Interface](<docs/topics/csharp/C%23筆記 - Interface.md>) | 介面、明確介面實作、反射、動態載入 DLL | [Provider](samples/csharp/P03_Interface/) |
| [Delegates](<docs/topics/csharp/C%23筆記 - Delegates.md>) | 委派、Lambda、`Func`、`Predicate` | [委派](samples/csharp/P02_Delegate/) |
| [Events](<docs/topics/csharp/C%23筆記 - Events.md>) | 事件、訂閱與退訂、`EventHandler`、`record`/`init`/`with` | [事件與觀察者比較](samples/csharp/P03_Events/) |
| [Extension Methods](<docs/topics/csharp/C%23筆記 - Extension Methods.md>) | 擴充方法 | — |
| [nullable](<docs/topics/csharp/C%23筆記 - nullable.md>) | 可為 null 的型別、`int?`、`?.`、`??`、`null!` | — |
| [in + readonly struct](<docs/topics/csharp/C%23 最佳實踐：in + readonly struct.md>) | `in`、`readonly struct`、`record`、`init`、`with` | — |

### .NET 執行機制

| 文章 | 關鍵詞 | 範例 |
|------|--------|------|
| [編譯流程](<docs/topics/dotnet/C%23筆記 - 編譯流程.md>) | Roslyn、CIL/IL、CLR、JIT、Assembly、中繼資料 | — |

### 集合與資料結構

| 文章 | 關鍵詞 | 範例 |
|------|--------|------|
| [陣列](<docs/topics/collections/C%23筆記 - ch04 - 陣列.md>) | `Array`、`foreach`、排序、不規則陣列 | [陣列](samples/collections/Ch04_Array/) |
| [列舉器與集合](docs/topics/collections/列舉器與集合.md) | `IEnumerator`、集合、`Dictionary` | — |
| [List 基礎與走訪](<docs/topics/collections/List 基礎與走訪.md>) | `List<T>`、新增、索引、走訪（Traverse）、`for`/`foreach` | [YieldTutorial](samples/collections/YieldTutorial/) |
| [List 記憶體配置與容量擴充](<docs/topics/collections/List 記憶體配置與容量擴充.md>) | 內部陣列、`Count`/`Capacity`、容量擴充、預留容量 | — |
| [IEnumerable 與列舉器協定](<docs/topics/collections/IEnumerable 與列舉器協定.md>) | 泛型讀法、介面約定、`IEnumerable`、`IEnumerator`、`MoveNext` | [YieldTutorial](samples/collections/YieldTutorial/) |
| [yield 運作與生命週期](<docs/topics/collections/yield 運作與生命週期.md>) | `yield return`、`yield break`、延遲執行、`Dispose`/`finally` | [YieldTutorial](samples/collections/YieldTutorial/) |
| [yield 與 List 取捨與回合事實案例](<docs/topics/collections/yield 與 List 取捨與回合事實案例.md>) | 重複列舉、可變輸入、`ToList`、`yield` 與 `List` 取捨 | [YieldTutorial](samples/collections/YieldTutorial/) |

### 設計模式

| 文章 | 關鍵詞 | 範例 |
|------|--------|------|
| [策略模式](<docs/topics/design/C%23筆記 - 策略模式.md>) | Strategy、演算法抽換 | [角色策略](samples/design/Pattern_Ch10_Strategy/) |
| [觀察者模式](<docs/topics/design/C%23筆記 - 觀察者模式.md>) | Observer、Push/Pull、事件比較 | [觀察者](samples/design/Pattern_Ch21_Observer/)、[事件比較](samples/csharp/P03_Events/) |

---

> 知識庫分類、文章格式與 `.scratch/` 暫存區維護規則見 [docs/agents/kb-rules.md](docs/agents/kb-rules.md)；講師與 Git 規範見 [AGENTS.md](AGENTS.md)。
