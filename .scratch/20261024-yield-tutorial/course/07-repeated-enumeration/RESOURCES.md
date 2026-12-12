# 重複列舉與可變輸入 Resources

## Knowledge

官方來源查證日期：2026-12-03；文件為 Microsoft Learn 當前版本（C# 語言參考記錄最新發行的語言版本；API 文件以 `view=net-10.0` 查閱），共用 Console 範例以 `net10.0`（SDK 11.0.100、.NET Runtime 10.0.15）驗證。

- [Microsoft Learn：Iterators — Understand deferred element production](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators#understand-deferred-element-production)
  主要閱讀來源。確認「Each new enumeration runs the iterator again」，並建議產生元素時不要夾帶無關副作用，因為呼叫端可能稍後或多次列舉。Use for：重新列舉會重跑主體、副作用重複的主張。
- [Microsoft Learn：Iterators — Choose an iterator or collection](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators#choose-an-iterator-or-collection)
  確認呼叫端需要穩定快照、索引存取或不重算的重複列舉時，應回傳完成的集合。Use for：本單元結尾指向單元 8 的理由。
- [C# 語言規格：15.16.6.1 Enumerable objects — General](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151661-general)、[15.16.6.2 The GetEnumerator method](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151662-the-getenumerator-or-getasyncenumerator-method)
  確認可列舉物件以引數值的複本初始化；每次 `GetEnumerator` 取得的列舉器都以這些保存的引數初始化。規格附註說明不同列舉器實例彼此不影響。Use for：「保存的是引數值（List 的參考），不是內容快照」與「新列舉器從頭開始」。
- [C# 語言規格：15.16.5.1 Enumerator objects — General](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151651-general)
  確認迭代器的列舉器初始為 before 狀態，且不支援 `IEnumerator.Reset`，呼叫會擲出 `System.NotSupportedException`。Use for：「要從頭只能取得新的列舉器」。
- [C# 語言規格：15.16.5.2 Advance the enumerator](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151652-advance-the-enumerator)
  確認 before 狀態的 `MoveNext` 從主體開頭執行；附註說明變數參照的物件內容在兩次 `MoveNext` 之間可能已改變。Use for：可變輸入。
- [.NET API：List&lt;T&gt;.GetEnumerator — Remarks](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.getenumerator?view=net-10.0)
  確認集合未變動時列舉器有效；新增、修改或刪除元素後列舉器失效，下一次 `MoveNext` 或 `Reset` 擲出 `InvalidOperationException`。也說明列舉結束後要從頭，必須建立新的列舉器。Use for：列舉期間修改 List 的對照。
- [.NET API：IEnumerator&lt;T&gt; — Remarks](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1?view=net-10.0#remarks)
  確認通用介面層級在集合被修改時「行為未定義」，`Reset` 可以不實作而擲出 `NotSupportedException`。Use for：不把 `List<T>` 的例外行為推廣到所有列舉器。
- [Microsoft Learn：CA1851 Possible multiple enumerations of IEnumerable collection](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1851)
  確認 `IEnumerable` 的列舉結果不會被計算一次後快取；列舉本身昂貴（如資料庫查詢）時多次列舉會傷害效能，有副作用時可能造成錯誤；對 yield 或 LINQ 產生的序列可改為具體化成集合。Use for：不泛化、指向單元 8。

HTML 預測題的較短程式 `Doubles`（輸出 `calls=0 A2 A4 B2 B4 B6 calls=5`）與兩種複習變化（`numbers.Add(3)` 移到第一個 `foreach` 之前得到 `calls=0 A2 A4 A6 B2 B4 B6 calls=6`；放進第一個 `foreach` 迴圈內則在 `A2` 之後擲出 `InvalidOperationException`），於 2026-12-03 以 SDK 11.0.100、`net10.0`、啟用 ImplicitUsings 的臨時專案實測。

## Wisdom (Communities)

本單元聚焦於可由執行輸出驗證的語言與 API 行為，目前無須委由外部社群裁決。

## Gaps

- LINQ 查詢（`Where`、`Select`、`Count()` 等）重複列舉時的各運算細節未在本單元驗證；CA1851 僅作為「不要假設結果被快取」的依據。
- C# 規格頁面章節已重新編號：迭代器章節由先前單元引用的 15.15.x 變為 15.16.x，第五、六單元 RESOURCES 與教材中的舊錨點（如 `#151552-advance-the-enumerator`、`#151554-dispose-of-resources`、`#15156-enumerable-objects`）已不存在於目前頁面。本單元只使用新錨點，舊單元的修正另行處理。
