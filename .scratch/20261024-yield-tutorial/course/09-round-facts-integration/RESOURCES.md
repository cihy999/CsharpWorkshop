# 如何整理一個回合的多項事實 Resources

## Knowledge

官方來源查證日期：2026-12-10；文件為 Microsoft Learn 當前版本（C# 語言參考記錄最新發行的語言版本；API 文件以 `view=net-10.0` 查閱），共用 Console 範例以 `net10.0`（SDK 11.0.100、.NET Runtime 10.0.15）驗證。

- [Microsoft Learn：Iterators（C# 程式設計指南）](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators)
  主要閱讀來源。涵蓋以 `yield return` 逐項產出序列元素、依條件分支決定產出項目，以及 `#choose-an-iterator-or-collection` 中比較迭代器與具體集合（如 `List<T>`）的選擇原則。Use for：回合事實 `EnumerateRoundFacts` 設計與 `List`／`yield` 取捨對照。
- [Microsoft Learn：yield statement（C# 語言參考）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
  確認當條件全部不成立、迭代器方法一路走到結尾而未執行任何 `yield return` 時，會自然產生空序列（0 個元素），不會擲出例外。Use for：平手且無額外事實（0 個事實）的行為依據。
- [.NET API：Enumerable.SequenceEqual&lt;TSource&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.sequenceequal?view=net-10.0)
  確認 `SequenceEqual` 會依序逐項比對兩條序列的長度與對應位置元素，唯有元素數量與順序完全一致時才回傳 `true`。Use for：驗證回合事實 `yield` 版本與 `List<int>` 版本在相同輸入下產生完全相同的值序列。
- [Microsoft Learn：Enumeration types（enum，C# 參考）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
  確認以具名常數集合表示有限狀態（如勝負平手 `BattleResult`）的語法與用途。Use for：最小回合資料中的 `BattleResult` 設計。
- [Microsoft Learn：Constants（const，C# 參考）](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constants)
  確認以編譯時期常數表示固定識別編號（如 `QuestVariableDefines` 中的 `RoundFact*` 整數常數）的用法。Use for：保留原案例常數命名並脫離外部遊戲專案依賴。

HTML 預測題的較短程式（輸出 `A:102 A:103 A:104 B:count=0 C:102 C:104`）於 2026-12-10 以 SDK 11.0.100、`net10.0`、啟用 ImplicitUsings 的臨時專案實測，測試完畢後已刪除臨時目錄。

## Wisdom (Communities)

本單元聚焦於最小型別設計、規則順序與 `yield`／`List<int>` 兩版本的等價性驗證與取捨，目前無須委由外部社群裁決。

## Gaps

- 本單元不實作完整遊戲戰鬥循環、任務進度儲存或事件系統；僅保留理解回合事實列舉所需的最小欄位與規則。
- 選讀延伸主題（列舉器完整手寫實作、編譯器狀態機、完整 LINQ 與 `IAsyncEnumerable<T>` 非同步串流）在主線筆記文末提供導覽入口，不在本單元正文展開。
