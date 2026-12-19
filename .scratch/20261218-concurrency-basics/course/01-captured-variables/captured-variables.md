# 單元 01：為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？

> 互動短課程入口：[0001-captured-variables.html](lessons/0001-captured-variables.html) ｜ 速查頁：[captured-variables.html](reference/captured-variables.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

為什麼在 `for (int i = 0; i < 10; i++)` 裡面呼叫 `Task.Run(() => Console.Write(i))`，常常會印出一連串 `10`（或大量重複數字），而不是 `0` 到 `9`？

## 一句話先講結論

**Lambda 閉包捕獲的是「外部變數本身」，不是建立 Lambda 當下的值。** 只要 Lambda 不是立刻執行，等它真的跑起來時，讀到的就是那個變數「當下最新的值」。

## 1. 這不是多執行緒專屬問題：單執行緒 `List<Action>` 對照

先不碰任何多執行緒。我們只把 5 個 Lambda 存進 `List<Action>`，等 `for` 迴圈跑完後才逐一呼叫：

```csharp
List<Action> buggyActions = new List<Action>();
for (int i = 0; i < 5; i++)
{
    buggyActions.Add(() => Console.Write($"{i} "));
}

foreach (Action action in buggyActions)
{
    action();
}
// 固定輸出：5 5 5 5 5
```

為什麼全是 `5`？
- `for (int i = 0; i < 5; i++)` 宣告的 `i` 在整個迴圈生命週期裡**只有一個變數位置**。
- 5 個 Lambda 全部指向這同一個 `i`。
- 迴圈結束的條件是 `i` 遞增為 `5`（`5 < 5` 不成立），因此之後依序執行這 5 個委派時，每一個都讀到 `5`。

### 解法：每次迭代建立獨立區域變數

```csharp
List<Action> fixedActions = new List<Action>();
for (int i = 0; i < 5; i++)
{
    int temp = i;
    fixedActions.Add(() => Console.Write($"{temp} "));
}
// 固定輸出：0 1 2 3 4
```

因為 `int temp = i;` 宣告在 `for` 迴圈的**大括號內部**，每次迭代都會配置一個彼此獨立的 `temp` 變數位置，讓當次建立的 Lambda 各自捕獲自己的 `temp`。

### 簡要對照：`foreach`（C# 5+）

從 **C# 5** 起，語言規格規定 `foreach` 的迭代變數在每次迭代都會建立獨立變數實例，因此：

```csharp
foreach (int n in new[] { 0, 1, 2, 3, 4 })
{
    foreachActions.Add(() => Console.Write($"{n} "));
}
// 固定輸出：0 1 2 3 4
```

注意：**只有 `foreach` 在 C# 5 改了這項規則，`for` 迴圈沒有改變**，因此 `for` 裡搭配延遲執行或並行 Lambda 時仍須建立區域暫存變數。

## 2. 最小必要並行工具：`Task.Run`、`Task.WaitAll` 與 `Thread`

在進入並行範例前，先認識本單元會用到的三個工具（深入機制留待後續單元）：

- `Task.Run(() => ...)`：把一段工作交給 .NET 執行緒集區（ThreadPool）在背景執行，並回傳一個代表該工作的 `Task`。
- `Task.WaitAll(tasks)`：讓主執行緒停下來等，直到陣列裡所有 `Task` 都執行完畢。
- `new Thread(() => ...)`：直接建立一條作業系統執行緒，呼叫 `Start()` 啟動、呼叫 `Join()` 等待它結束。

## 3. 並行迴圈陷阱與修正

當你在 `for` 迴圈裡啟動 10 個 `Task.Run`（或 `Thread`）：

```csharp
Task[] buggyTasks = new Task[10];
for (int i = 0; i < 10; i++)
{
    buggyTasks[i] = Task.Run(() => Console.Write($"{i} "));
}
Task.WaitAll(buggyTasks);
```

1. 主執行緒的 `for` 迴圈只負責把 10 個工作排隊送出去，幾微秒就跑完，此時 `i` 已經變成 `10`。
2. 背景執行緒實際開始執行 Lambda 時，讀到的往往已經是 `10`（或迴圈跑到一半的某個重複值）。
3. 改用傳統 `new Thread(...).Start()` 也會踩到完全一樣的坑，因為所有執行緒依然共享同一個 `i`。

### 修正版與「排程順序不保證」提醒

```csharp
Task[] fixedTasks = new Task[10];
for (int i = 0; i < 10; i++)
{
    int temp = i;
    fixedTasks[i] = Task.Run(() => Console.Write($"{temp} "));
}
Task.WaitAll(fixedTasks);
```

修正後，請明確區分兩件事：
- **必然成立（不變量）**：`0` 到 `9` 這 10 個數字**恰好各出現一次**，不會再出現 `10` 或重複值。
- **不保證成立（非決定性）**：**輸出順序不保證是 `0 1 2 ... 9`**。任務由 `TaskScheduler`（與作業系統執行緒排程器）決定何時執行，每次跑出來的順序可能都不同。

## 4. 實際執行觀察

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 01
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01
```

## 5. 修改練習與檢核

請開啟互動短課程 [0001-captured-variables.html](lessons/0001-captured-variables.html#change) 完成預測題、修改練習與解釋題；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- `static` Lambda（C# 9+）：若想讓編譯器強制禁止某個 Lambda 意外捕獲外部變數，可加上 `static` 修飾詞（例如 `static x => x * 2`）。
- 閉包的底層編譯：C# 編譯器會將被捕獲的區域變數「提升（hoist）」為編譯器產生類別的欄位，這也是為什麼外部方法結束後該變數仍不會立刻被回收。
