---
title: yield 與 List 取捨與回合事實案例
tags: [C#, Collections, yield, List, .NET10]
---

# yield 與 List 取捨與回合事實案例

本篇整理重複列舉迭代器的行為、`yield` 與 `List<T>`／`ToList()` 的實務選擇準則，以及完整的「回合事實」對照案例。

## 重複列舉與可變輸入

呼叫迭代器方法拿到的 `IEnumerable<T>` 代表「如何產生元素的規則」，**不是已經保存好的結果清單**：

1. **每次 `foreach` 都會從頭重跑**：再次列舉同一個序列會取得新的列舉器、從方法開頭重新計算，若主體有副作用（例如遞增計數、寫紀錄、I/O）會重複發生。
2. **兩次列舉之間修改外部輸入，結果會跟著變**：因為第二次列舉時會重新讀取當下的資料狀態。
3. **區分兩種不同情境**：
   - **兩次列舉之間修改輸入清單**：合法，兩次列舉分別看到修改前與修改後的內容。
   - **同一次 `foreach` 列舉期間修改底層 `List<T>`**：下一次推進列舉器會擲出 `InvalidOperationException`。
4. **不同列舉器各自獨立**：同一個序列開出的兩個列舉器各記各的進度，互不干擾；且不支援 `Reset()`（會擲出 `NotSupportedException`）。

## 何時選 `yield`，何時選 `List<T>` 或 `ToList()`？

| 消費情境 | 建議寫法 | 原因 |
|---|---|---|
| 單次 `foreach` 走訪、找到目標就提前 `break` | `yield return` | 按需產出，提前停止就不算後面的元素，也不必先建中介 `List<T>` |
| 會多次走訪同一份結果、且不希望重算或受後續輸入異動影響 | 直接回傳 `List<T>`，或由消費端呼叫 `.ToList()` | 立即執行並將結果具體化（materialize）成固定快照 |
| 呼叫端需要 `Count` 屬性、索引 `[i]`、排序或隨機存取 | `List<T>` | `IEnumerable<T>` 本身不提供索引或 O(1) 計數 |

### 效能比較前提（不要過度簡化）

- **不要宣稱 `yield`「零配置」或「一定更快」**：呼叫迭代器方法仍會配置可列舉／列舉器物件；若同一個序列被重複完整列舉多次，反覆重算的成本反而可能高於先存成 `List<T>`。
- **取捨看消費方式**：單次或部分消費 → `yield` 有優勢；多次消費或需要快照／索引 → `List<T>`／`ToList()` 更合適。

## 實戰對照：回合事實（Round Facts）

以最小型別表達「一個格鬥回合可能同時成立 0 個、1 個或多個事實」：

- **輸入**：`FightingRoomBattleRoundData`（`BattleResult`：`Draw`／`Win`／`Lose`、`CurrentHp`、`MaxHp`、`OpponentRingOut`）。
- **條件與順序**：勝負（`Lose` 或 `Win` → 若滿血再產出 `Perfect`）→ 接著獨立判斷 `OpponentRingOut`。當所有條件都不成立（例如 `Draw` 且無其他事件）時，產出空序列（0 個元素）。

### `yield` 版本（逐項產出）

```csharp
private static IEnumerable<int> EnumerateRoundFacts(FightingRoomBattleRoundData round)
{
    if (round.Result == BattleResult.Lose)
    {
        yield return QuestVariableDefines.RoundFactSelfLose;
    }
    else if (round.Result == BattleResult.Win)
    {
        yield return QuestVariableDefines.RoundFactSelfWin;
        if (round.CurrentHp == round.MaxHp)
        {
            yield return QuestVariableDefines.RoundFactSelfPerfect;
        }
    }

    if (round.OpponentRingOut)
    {
        yield return QuestVariableDefines.RoundFactOpponentRingOut;
    }
}
```

### `List<int>` 版本（先收集再回傳）

```csharp
private static List<int> CollectRoundFacts(FightingRoomBattleRoundData round)
{
    List<int> facts = new List<int>();

    if (round.Result == BattleResult.Lose)
    {
        facts.Add(QuestVariableDefines.RoundFactSelfLose);
    }
    else if (round.Result == BattleResult.Win)
    {
        facts.Add(QuestVariableDefines.RoundFactSelfWin);
        if (round.CurrentHp == round.MaxHp)
        {
            facts.Add(QuestVariableDefines.RoundFactSelfPerfect);
        }
    }

    if (round.OpponentRingOut)
    {
        facts.Add(QuestVariableDefines.RoundFactOpponentRingOut);
    }

    return facts;
}
```

- **值序列等價**：對於相同輸入與相同條件順序，兩版本完整列舉的元素與順序完全一致（例如滿血獲勝且對手掉出場外，依序產出 `RoundFactSelfWin` → `RoundFactSelfPerfect` → `RoundFactOpponentRingOut`）。
- **簡單記法**：
  - `IEnumerable<int>`：我可以依序提供多個 `int`
  - `yield return x`：這次先交出 `x` 並暫停
  - `foreach`：一直取，直到沒有下一個值為止

## 對應範例

可於 [YieldTutorial](../../../samples/collections/YieldTutorial/) 執行：

```powershell
dotnet run --project samples/collections/YieldTutorial -- 07
dotnet run --project samples/collections/YieldTutorial -- 08
dotnet run --project samples/collections/YieldTutorial -- 09
```

## 選讀延伸

- **完整手寫列舉器（`IEnumerable<T>`／`IEnumerator<T>`）**：[.NET API：IEnumerator&lt;T&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1?view=net-10.0)
- **編譯器狀態機與 IL 結構**：[C# 語言規格：15.16 Iterators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#1516-iterators)
- **完整 LINQ 查詢與運算子**：[Microsoft Learn：LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/)
- **非同步串流（`IAsyncEnumerable<T>` 與 `await foreach`）**：[Microsoft Learn：Generate and consume async streams](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/generate-consume-asynchronous-stream)

## 來源

- [Microsoft Learn：yield 陳述式](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Microsoft Learn：Enumerable.ToList（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.tolist?view=net-10.0)
- [Microsoft Learn：List&lt;T&gt;.GetEnumerator 備註（.NET 10）](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.getenumerator?view=net-10.0#remarks)
- [C# 語言規格：15.16.6.1 Enumerable objects](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151661-general)
- 原始素材脈絡：整理自專案原 `yield筆記.md` 的格鬥回合事實問答案例（已移除原素材的外部檔案行號依賴，改以獨立可執行的最小型別呈現）。
