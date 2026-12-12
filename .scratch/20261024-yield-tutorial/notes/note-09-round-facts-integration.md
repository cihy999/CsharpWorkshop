# 課堂筆記 09: 如何整理一個回合的多項事實？

## 課堂練習的回答

### 01 / 最小回合資料與規則順序

當玩家平手、血量 50/100 且對手未場外時，EnumerateRoundFacts 會讓 foreach 執行幾次？

答：零次且直接結束迴圈。

### 02 / 同條件的 List 與 yield 版本對照

對於同一筆有效的回合資料，完整列舉 EnumerateRoundFacts 與 CollectRoundFacts 的結果有什麼關係？

答：元素值與順序都相同。

### 03 / 回到原案例：什麼時候選哪一種？

若消費端需要先把回合事實印進日誌、再統計總數並重複讀取兩次，哪種做法較合適？

答：用清單保存後再重用。

### 04 / 預測條件組合的事實與順序

預測：

```text
A:102
A:103
A:104
B:count=0
C:102
C:104
```

### 05 / 修改練習：加入「時間到」新規則並同步兩版本

```csharp
public static void RunExercise()
{
    FightingRoomBattleRoundData timeUpDraw = new FightingRoomBattleRoundData(
        BattleResult.Draw,
        currentHp: 50,
        maxHp: 100,
        opponentRingOut: false,
        timeUp: true);

    FightingRoomBattleRoundData timeUpPerfectWin = new FightingRoomBattleRoundData(
        BattleResult.Win,
        currentHp: 100,
        maxHp: 100,
        opponentRingOut: false,
        timeUp: true);

    FightingRoomBattleRoundData timeUpLose = new FightingRoomBattleRoundData(
        BattleResult.Lose,
        currentHp: 20,
        maxHp: 100,
        opponentRingOut: false,
        timeUp: true);

    CompareRound("練習案例 1（1 個事實）：平手且時間到", timeUpDraw, EnumerateRoundFactsExercise, CollectRoundFactsExercise);
    CompareRound("練習案例 2（3 個事實）：滿血獲勝且時間到", timeUpPerfectWin, EnumerateRoundFactsExercise, CollectRoundFactsExercise);
    CompareRound("練習案例 3（2 個事實）：落敗且時間到", timeUpLose, EnumerateRoundFactsExercise, CollectRoundFactsExercise);
}

private static IEnumerable<int> EnumerateRoundFactsExercise(FightingRoomBattleRoundData round)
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

    if (round.TimeUp)
    {
        yield return QuestVariableDefines.RoundFactTimeUp;
    }
}

private static List<int> CollectRoundFactsExercise(FightingRoomBattleRoundData round)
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

    if (round.TimeUp)
    {
        facts.Add(QuestVariableDefines.RoundFactTimeUp);
    }

    return facts;
}
```

預測：

```text
練習案例 1（1 個事實）：平手且時間到
  yield 版本：RoundFactTimeUp(105)
  List  版本：RoundFactTimeUp(105)
  兩版本值序列相同：True
練習案例 2（3 個事實）：滿血獲勝且時間到
  yield 版本：RoundFactSelfWin(102), RoundFactSelfPerfect(103), RoundFactTimeUp(105)
  List  版本：RoundFactSelfWin(102), RoundFactSelfPerfect(103), RoundFactTimeUp(105)
  兩版本值序列相同：True
練習案例 3（2 個事實）：落敗且時間到
  yield 版本：RoundFactSelfLose(101), RoundFactTimeUp(105)
  List  版本：RoundFactSelfLose(101), RoundFactTimeUp(105)
  兩版本值序列相同：True
```

- 平手回合變成 1 個事實。
- 所有案例的兩版本 SequenceEqual 皆為 True。

### 合上教材，用自己的話說

為什麼回合事實案例的結果數量可能是 0 個、1 個或多個？條件判斷的先後順序會如何影響輸出序列？

答：根據條件判斷決定事實數量，全部條件都不成立時是 0 個（如平手且無額外事件）、只有單一條件成立時是 1 個、獨立或巢狀條件同時成立時是多個；條件判斷的先後順序會決定列舉的停留位置、新增元素的順位。

---

在相同有效輸入下，`EnumerateRoundFacts`（`yield`）與 `CollectRoundFacts`（`List<int>`）完整列舉出的值序列有什麼關係？如果消費端分別是「只走訪一次或找到特定事實就停」與「需要總數並重複走訪兩次」，你會怎麼選？

答：

兩者數值結果、順序皆相同。如果消費端「只走訪一次或找到特定事實就停」就使用 `yield` 版本；如果「需要總數並重複走訪兩次」就使用 `List<int>` 版本。

> 補充：
> 在實務上如果既有 API 只提供 yield 版本（回傳 `IEnumerable<int>`），需要總數或重複走訪的消費端也可以先呼叫 `.ToList()` 將結果保存成清單後再重用，不一定得改寫提供端方法。

---

如果在 `EnumerateRoundFacts` 中把 `TimeUp` 規則移到勝負判斷之前，兩版本要維持一致需要怎麼做？輸出順序會出現什麼變化？

答：

需要把 `CollectRoundFacts` 中的 `TimeUp` 規則移到勝負判斷之前。輸出順序舉「練習案例 2（3 個事實）：滿血獲勝且時間到」為例：

```text
練習案例 2（3 個事實）：滿血獲勝且時間到
  yield 版本：RoundFactTimeUp(105), RoundFactSelfWin(102), RoundFactSelfPerfect(103)
  List  版本：RoundFactTimeUp(105), RoundFactSelfWin(102), RoundFactSelfPerfect(103)
  兩版本值序列相同：True
```
