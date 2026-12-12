# List 與 yield 共用 Console 範例

對應知識文章：[List 基礎與走訪](<../../../docs/topics/collections/List 基礎與走訪.md>)（`01`）、[IEnumerable 與列舉器協定](<../../../docs/topics/collections/IEnumerable 與列舉器協定.md>)（`02`、`03`）、[yield 運作與生命週期](<../../../docs/topics/collections/yield 運作與生命週期.md>)（`04`、`05`、`06`）、[yield 與 List 取捨與回合事實案例](<../../../docs/topics/collections/yield 與 List 取捨與回合事實案例.md>)（`07`、`08`、`09`）。

目標框架：`net10.0`。2026-10-24 確認本機 SDK 為 `10.0.402`，依可用 SDK 選用 .NET 10；未修改既有範例框架。2026-11-23 本機 SDK 為 `11.0.100`，仍以 `net10.0` 建置，並於 .NET Runtime 10.0.15 執行；2026-12-03、2026-12-05、2026-12-10 重新確認相同。目標框架未變更。無額外 NuGet 套件。

從 repo 根目錄執行：

```powershell
dotnet build samples/collections/YieldTutorial/YieldTutorial.csproj
dotnet run --project samples/collections/YieldTutorial -- 01
dotnet run --project samples/collections/YieldTutorial -- 01-answer
dotnet run --project samples/collections/YieldTutorial -- 02
dotnet run --project samples/collections/YieldTutorial -- 02-answer
dotnet run --project samples/collections/YieldTutorial -- 03
dotnet run --project samples/collections/YieldTutorial -- 03-answer
dotnet run --project samples/collections/YieldTutorial -- 04
dotnet run --project samples/collections/YieldTutorial -- 04-answer
dotnet run --project samples/collections/YieldTutorial -- 05
dotnet run --project samples/collections/YieldTutorial -- 05-answer
dotnet run --project samples/collections/YieldTutorial -- 06
dotnet run --project samples/collections/YieldTutorial -- 06-answer
dotnet run --project samples/collections/YieldTutorial -- 07
dotnet run --project samples/collections/YieldTutorial -- 07-answer
dotnet run --project samples/collections/YieldTutorial -- 08
dotnet run --project samples/collections/YieldTutorial -- 08-answer
dotnet run --project samples/collections/YieldTutorial -- 09
dotnet run --project samples/collections/YieldTutorial -- 09-answer
```

在本資料夾內執行時，可改用 `dotnet run -- 02` 等較短指令。

省略選項時預設執行 `01`。`Program.cs` 負責選擇單元；`ListBasics.cs` 包含第一單元，`EnumerableContract.cs` 包含第二單元，`EnumeratorProtocol.cs` 包含第三單元，`YieldSuspension.cs` 包含第四單元，`DeferredExecution.cs` 包含第五單元，`TerminationAndCleanup.cs` 包含第六單元，`RepeatedEnumeration.cs` 包含第七單元，`YieldOrList.cs` 包含第八單元，`RoundFactsIntegration.cs` 包含第九單元，各自附修改題參考解。九個主線單元皆收錄於同一專案。

`01` 固定輸出：

```text
新增前：
10
20
30
索引 0：
10
索引 3：
40
新增後：
10
20
30
40
```

`01-answer` 固定輸出：

```text
修改後的索引 1：
25
修改後的完整清單：
10
25
30
40
50
```

`02` 固定輸出：

```text
同一個物件：True
透過 list 列舉：
10
20
30
40
透過 sequence 列舉：
10
20
30
40
方法回傳的序列：
10
20
30
40
```

`02-answer` 固定輸出：

```text
sequence 列舉：
1
2
3
4
```

`03` 固定輸出：

```text
foreach：
10
20
30
手動列舉：
10
20
30
逐次呼叫 MoveNext：
第 1 次：True，Current = 10
第 2 次：True，Current = 20
第 3 次：True，Current = 30
第 4 次：False，已結束，不讀 Current
第 5 次：False，仍然結束
空序列 foreach 開始
空序列 foreach 結束
空序列第 1 次 MoveNext：False
```

`03-answer` 固定輸出：

```text
第 1 個：2
第 2 個：4
第 3 個：6
第 4 個：8
共 4 個元素，MoveNext 呼叫 5 次
```

`04` 固定輸出：

```text
return 寫法：
[產生端] 三個值都放進 List，用 return 一次交出
[消費端] 取得 10
[消費端] 取得 20
[消費端] 取得 30
yield return 寫法：
[產生端] yield return 10
[消費端] 取得 10
[產生端] yield return 20
[消費端] 取得 20
[產生端] yield return 30
[消費端] 取得 30
[產生端] 走到方法結尾
逐次要求 CountUp 的元素：
[消費端] 要求第 1 個
[產生端] 從方法開頭執行，count = 0
[產生端] 位置 1：產出 count = 10
[消費端] MoveNext = True，Current = 10
[消費端] 先處理別的事，還沒要求下一個
[消費端] 要求第 2 個
[產生端] 從位置 1 之後繼續，count = 10
[產生端] 位置 2：產出 count = 20
[消費端] MoveNext = True，Current = 20
[消費端] 要求第 3 個
[產生端] 從位置 2 之後繼續，count = 20
[產生端] 位置 3：產出 count = 30
[消費端] MoveNext = True，Current = 30
[消費端] 要求第 4 個
[產生端] 從位置 3 之後繼續，走到方法結尾
[消費端] MoveNext = False，序列結束，不讀 Current
```

`04-answer` 固定輸出：

```text
[產生端] 從方法開頭執行，count = 1
[產生端] 位置 1：產出 count = 2
[消費端] 取得 2
[產生端] 從位置 1 之後繼續，count = 2
[產生端] 新增的位置：產出 count + 100 = 102
[消費端] 取得 102
[產生端] 從新增的位置之後繼續，count = 2
[產生端] 位置 2：產出 count = 4
[消費端] 取得 4
[產生端] 從位置 2 之後繼續，count = 4
[產生端] 位置 3：產出 count = 8
[消費端] 取得 8
[產生端] 從位置 3 之後繼續，走到方法結尾
[消費端] 共取得 4 個值
```

`05` 固定輸出：

```text
情境 1：取得列舉器，但不要求元素
[消費端] 呼叫 Steps() 之前
[消費端] 呼叫 Steps() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 不再要求元素
情境 2：只要求 2 個元素
[消費端] 呼叫 Steps() 之前
[消費端] 呼叫 Steps() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 第 1 次 MoveNext() 之前
[產生端] 進入方法主體
[產生端] 產出 1
[消費端] 第 1 次 MoveNext() 之後：True，Current = 1
[消費端] 第 2 次 MoveNext() 之前
[產生端] 從產出 1 之後繼續，產出 2
[消費端] 第 2 次 MoveNext() 之後：True，Current = 2
[消費端] 不再要求元素
情境 3：要求到序列結束
[消費端] 呼叫 Steps() 之前
[消費端] 呼叫 Steps() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 第 1 次 MoveNext() 之前
[產生端] 進入方法主體
[產生端] 產出 1
[消費端] 第 1 次 MoveNext() 之後：True，Current = 1
[消費端] 第 2 次 MoveNext() 之前
[產生端] 從產出 1 之後繼續，產出 2
[消費端] 第 2 次 MoveNext() 之後：True，Current = 2
[消費端] 第 3 次 MoveNext() 之前
[產生端] 從產出 2 之後繼續，產出 3
[消費端] 第 3 次 MoveNext() 之後：True，Current = 3
[消費端] 第 4 次 MoveNext() 之前
[產生端] 從產出 3 之後繼續，走到方法結尾
[消費端] 第 4 次 MoveNext() 之後：False，序列結束
[消費端] 不再要求元素
對照：同樣回傳 IEnumerable<int>，但不是迭代器
[消費端] 呼叫 StepsWithList() 之前
[產生端] 進入 StepsWithList() 主體，建立 List
[產生端] 用 return 交出 List
[消費端] 呼叫 StepsWithList() 之後，尚未列舉
```

`05-answer` 固定輸出：

```text
情境 1：取得列舉器，但不要求元素
[消費端] 呼叫 StepsMoved() 之前
[消費端] 呼叫 StepsMoved() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 不再要求元素
情境 2：只要求 2 個元素
[消費端] 呼叫 StepsMoved() 之前
[消費端] 呼叫 StepsMoved() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 第 1 次 MoveNext() 之前
[產生端] 產出 1
[消費端] 第 1 次 MoveNext() 之後：True，Current = 1
[消費端] 第 2 次 MoveNext() 之前
[產生端] 從產出 1 之後繼續，產出 2
[消費端] 第 2 次 MoveNext() 之後：True，Current = 2
[消費端] 不再要求元素
情境 3：要求到序列結束
[消費端] 呼叫 StepsMoved() 之前
[消費端] 呼叫 StepsMoved() 之後
[消費端] GetEnumerator() 之前
[消費端] GetEnumerator() 之後
[消費端] 第 1 次 MoveNext() 之前
[產生端] 產出 1
[消費端] 第 1 次 MoveNext() 之後：True，Current = 1
[消費端] 第 2 次 MoveNext() 之前
[產生端] 從產出 1 之後繼續，產出 2
[消費端] 第 2 次 MoveNext() 之後：True，Current = 2
[消費端] 第 3 次 MoveNext() 之前
[產生端] 移動過來的標記
[產生端] 從產出 2 之後繼續，產出 3
[消費端] 第 3 次 MoveNext() 之後：True，Current = 3
[消費端] 第 4 次 MoveNext() 之前
[產生端] 從產出 3 之後繼續，走到方法結尾
[消費端] 第 4 次 MoveNext() 之後：False，序列結束
[消費端] 不再要求元素
```

`06` 固定輸出：

```text
路徑 1：正常走到方法結尾
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 取得 1
[產生端] 從產出 1 之後繼續
[產生端] 產出 2
[消費端] 取得 2
[產生端] 從產出 2 之後繼續
[產生端] 產出 3
[消費端] 取得 3
[產生端] 從產出 3 之後繼續
[產生端] 迴圈正常走完
[產生端] finally：釋放資源
[產生端] 走到方法結尾
[消費端] foreach 結束
路徑 2：產生端 yield break 提早結束
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 取得 1
[產生端] 從產出 1 之後繼續
[產生端] 遇到 n = 2，執行 yield break
[產生端] finally：釋放資源
[消費端] foreach 結束
路徑 3：消費端取得 1 個元素後 break
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 取得 1
[消費端] 執行 break，離開 foreach
[產生端] finally：釋放資源
[消費端] foreach 結束
對照 1：手動列舉取得 1 個元素後離開 using
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 手動取得 1
[消費端] 準備離開 using
[產生端] finally：釋放資源
[消費端] 已離開 using
對照 2：取得列舉器但從未 MoveNext 就離開 using
[消費端] 已取得列舉器，但不呼叫 MoveNext
[消費端] 已離開 using
```

`06-answer` 固定輸出：

```text
練習 A：stopAt = 3，消費端在 4 才 break
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 取得 1
[產生端] 從產出 1 之後繼續
[產生端] 產出 2
[消費端] 取得 2
[產生端] 從產出 2 之後繼續
[產生端] 遇到 n = 3，執行 yield break
[產生端] finally：釋放資源
[消費端] foreach 結束
練習 B：stopAt = 3，消費端在 2 就 break
[產生端] 開啟資源（進入 try）
[產生端] 產出 1
[消費端] 取得 1
[產生端] 從產出 1 之後繼續
[產生端] 產出 2
[消費端] 取得 2
[消費端] 達到消費端上限 2，執行 break
[產生端] finally：釋放資源
[消費端] foreach 結束
```

`07` 固定輸出：

```text
情境 1：固定輸入，同一個序列列舉兩次
[消費端] 第 1 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 1 次計算）
[消費端] 取得 1
[產生端] 計算 2 的平方（第 2 次計算）
[消費端] 取得 4
[產生端] 計算 3 的平方（第 3 次計算）
[消費端] 取得 9
[消費端] 第 2 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 4 次計算）
[消費端] 取得 1
[產生端] 計算 2 的平方（第 5 次計算）
[消費端] 取得 4
[產生端] 計算 3 的平方（第 6 次計算）
[消費端] 取得 9
[消費端] 累計計算 6 次
情境 2：兩次列舉之間改變輸入
[消費端] 第 1 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 1 次計算）
[消費端] 取得 1
[產生端] 計算 2 的平方（第 2 次計算）
[消費端] 取得 4
[產生端] 計算 3 的平方（第 3 次計算）
[消費端] 取得 9
[消費端] 兩次列舉之間：numbers.Add(4)
[消費端] 第 2 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 4 次計算）
[消費端] 取得 1
[產生端] 計算 2 的平方（第 5 次計算）
[消費端] 取得 4
[產生端] 計算 3 的平方（第 6 次計算）
[消費端] 取得 9
[產生端] 計算 4 的平方（第 7 次計算）
[消費端] 取得 16
[消費端] 累計計算 7 次
情境 3：同一個序列取得兩個列舉器
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 1 次計算）
[消費端] first.MoveNext() = True，Current = 1
[產生端] 計算 2 的平方（第 2 次計算）
[消費端] first.MoveNext() = True，Current = 4
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 3 次計算）
[消費端] second.MoveNext() = True，Current = 1
[產生端] 計算 3 的平方（第 4 次計算）
[消費端] first.MoveNext() = True，Current = 9
對照：列舉期間修改 List（另一種情境）
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 1 次計算）
[消費端] 取得 1，在列舉期間執行 source.Add(99)
[消費端] 要求下一個元素時擲出 InvalidOperationException
```

`07-answer` 固定輸出：

```text
[消費端] 第 1 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 1 次計算）
[消費端] 取得 1
[產生端] 計算 2 的平方（第 2 次計算）
[消費端] 取得 4
[產生端] 計算 3 的平方（第 3 次計算）
[消費端] 取得 9
練習 A：numbers.Remove(2)，再 numbers.Add(5)
[消費端] 第 2 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 4 次計算）
[消費端] 取得 1
[產生端] 計算 3 的平方（第 5 次計算）
[消費端] 取得 9
[產生端] 計算 5 的平方（第 6 次計算）
[消費端] 取得 25
練習 B：numbers = new List<int> { 7 }
[消費端] 第 3 次列舉
[產生端] 開始一次新的走訪
[產生端] 計算 1 的平方（第 7 次計算）
[消費端] 取得 1
[產生端] 計算 3 的平方（第 8 次計算）
[消費端] 取得 9
[產生端] 計算 5 的平方（第 9 次計算）
[消費端] 取得 25
[消費端] 累計計算 9 次
```

`08` 固定輸出：

```text
比較 1：只取第 1 個元素（部分消費）
版本 A：yield 逐項提供
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 1 次計算）
[消費端] 取得 10，提前 break
[消費端] 累計計算 1 次
版本 B：先建立 List 再回傳
[產生端] List：建立結果清單並一次算完
[產生端] List：計算 1 * 10（第 1 次計算）
[產生端] List：計算 2 * 10（第 2 次計算）
[產生端] List：計算 3 * 10（第 3 次計算）
[產生端] List：計算 4 * 10（第 4 次計算）
[消費端] 取得 10，提前 break
[消費端] 累計計算 4 次
比較 2：完整走訪兩次（重複使用）
版本 A：同一個 yield 序列走訪兩次
[消費端] 第 1 次列舉
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 1 次計算）
[消費端] 取得 10
[產生端] yield：計算 2 * 10（第 2 次計算）
[消費端] 取得 20
[產生端] yield：計算 3 * 10（第 3 次計算）
[消費端] 取得 30
[產生端] yield：計算 4 * 10（第 4 次計算）
[消費端] 取得 40
[消費端] 第 2 次列舉
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 5 次計算）
[消費端] 取得 10
[產生端] yield：計算 2 * 10（第 6 次計算）
[消費端] 取得 20
[產生端] yield：計算 3 * 10（第 7 次計算）
[消費端] 取得 30
[產生端] yield：計算 4 * 10（第 8 次計算）
[消費端] 取得 40
[消費端] 累計計算 8 次
版本 B：先 ToList() 保存結果，再走訪兩次
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 1 次計算）
[產生端] yield：計算 2 * 10（第 2 次計算）
[產生端] yield：計算 3 * 10（第 3 次計算）
[產生端] yield：計算 4 * 10（第 4 次計算）
[消費端] ToList() 完成，已保存 4 個結果，目前累計計算 4 次
[消費端] 第 1 次列舉
[消費端] 取得 10
[消費端] 取得 20
[消費端] 取得 30
[消費端] 取得 40
[消費端] 第 2 次列舉
[消費端] 取得 10
[消費端] 取得 20
[消費端] 取得 30
[消費端] 取得 40
[消費端] 累計計算 4 次
比較 3：ToList() 保存整數結果後，再修改來源清單
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 1 次計算）
[產生端] yield：計算 2 * 10（第 2 次計算）
[產生端] yield：計算 3 * 10（第 3 次計算）
[消費端] 來源執行 mutableSource.Add(4)
[消費端] 走訪已保存的 snapshot
[消費端] 取得 10
[消費端] 取得 20
[消費端] 取得 30
[消費端] 累計計算 3 次
```

`08-answer` 固定輸出：

```text
[產生端] yield：開始一次新的走訪
[產生端] yield：計算 1 * 10（第 1 次計算）
[產生端] yield：計算 2 * 10（第 2 次計算）
[產生端] yield：計算 3 * 10（第 3 次計算）
[消費端] 已保存 3 個結果，第 1 個是 10
[消費端] 總和 = 60
[消費端] 兩次使用之間：numbers.Add(4)
[消費端] 第 2 次使用 saved
[消費端] 取得 10
[消費端] 取得 20
[消費端] 取得 30
[消費端] 累計計算 3 次
```

`09` 固定輸出：

```text
案例 1（0 個事實）：平手且未場外
  yield 版本：（無事實）
  List  版本：（無事實）
  兩版本值序列相同：True
案例 2（1 個事實）：一般落敗
  yield 版本：RoundFactSelfLose (101)
  List  版本：RoundFactSelfLose (101)
  兩版本值序列相同：True
案例 3（2 個事實）：滿血獲勝（未場外）
  yield 版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103)
  List  版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103)
  兩版本值序列相同：True
案例 4（3 個事實，原案例情境）：滿血獲勝且對手場外
  yield 版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103), RoundFactOpponentRingOut (104)
  List  版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103), RoundFactOpponentRingOut (104)
  兩版本值序列相同：True
```

`09-answer` 固定輸出：

```text
練習案例 1（1 個事實）：平手且時間到
  yield 版本：RoundFactTimeUp (105)
  List  版本：RoundFactTimeUp (105)
  兩版本值序列相同：True
練習案例 2（3 個事實）：滿血獲勝且時間到
  yield 版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103), RoundFactTimeUp (105)
  List  版本：RoundFactSelfWin (102), RoundFactSelfPerfect (103), RoundFactTimeUp (105)
  兩版本值序列相同：True
練習案例 3（2 個事實）：落敗且時間到
  yield 版本：RoundFactSelfLose (101), RoundFactTimeUp (105)
  List  版本：RoundFactSelfLose (101), RoundFactTimeUp (105)
  兩版本值序列相同：True
```
