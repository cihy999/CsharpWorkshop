# 何時選 yield，何時保存成 List Resources

## Knowledge

官方來源查證日期：2026-12-05；文件為 Microsoft Learn 當前版本（C# 語言參考記錄最新發行的語言版本；API 文件以 `view=net-10.0` 查閱），共用 Console 範例以 `net10.0`（SDK 11.0.100、.NET Runtime 10.0.15）驗證。

- [Microsoft Learn：Iterators — Choose an iterator or collection](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators#choose-an-iterator-or-collection)
  主要閱讀來源。說明何時選迭代器（呼叫端逐項消費、可能提早停止、避免先建好完整集合）以及何時改回傳完成的集合（需要穩定快照、索引存取、不重算的重複列舉，或工作必須在方法返回前完成）。Use for：本單元核心選擇準則。
- [.NET API：Enumerable.ToList&lt;TSource&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.tolist?view=net-10.0)
  確認 `ToList<TSource>(IEnumerable<TSource>)` 會強制立即求值（forces immediate query evaluation）並回傳包含結果元素的 `List<T>`，可用於將序列結果實體化為具體集合。Use for：`ToList()` 立即消費序列並建立結果清單的說明。
- [.NET API：List&lt;T&gt;(IEnumerable&lt;T&gt;) 建構函式](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.-ctor?view=net-10.0)
  確認以 `IEnumerable<T>` 初始化 `List<T>` 時會走訪來源並將元素複製到新清單中；對參考型別元素而言，複製的是參考（淺層複製），而非複製物件本體。Use for：區分保存輸出元素與深層複製來源物件。
- [Microsoft Learn：CA1851 Possible multiple enumerations of IEnumerable collection](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1851)
  確認 `IEnumerable` 的結果不會自動快取，多次列舉會重複執行計算或副作用；當需要多次走訪時，可先透過 `ToList()` 或 `ToArray()` 實體化。Use for：不將 `IEnumerable<T>` 視為結果快取的依據。
- [C# 語言規格：15.16.6.1 Enumerable objects — General](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/classes#151661-general)
  確認呼叫回傳 `IEnumerable<T>` 的迭代器方法時會產生可列舉物件，並以引數複本初始化；顯示 `yield` 並非零配置。Use for：不宣稱 `yield` 零配置或必定更快的技術前提。

HTML 預測題的較短程式 `AddOne`（輸出 `A=0 B=3 S2 S3 S4 C=3`）於 2026-12-05 以 SDK 11.0.100、`net10.0`、啟用 ImplicitUsings 的臨時專案實測，測試完畢後已刪除臨時目錄。

## Wisdom (Communities)

本單元聚焦於可由計算次數與官方規格驗證的選擇準則，目前無須委由外部社群裁決。

## Gaps

- 本單元不建立微基準測試（benchmark），不討論特定資料量下的精確執行時間或 GC 世代細節；只交代可由公開語意與實測計算次數確認的成本前提。
- 參考型別元素被修改的完整深拷貝設計不在本單元實作，僅交代 `List<T>` 只複製元素（值或參考）的邊界。
