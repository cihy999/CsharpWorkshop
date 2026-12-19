# 課堂筆記 01: 為什麼 `for` 迴圈裡啟動 `Task.Run` 會全部印出同一個值？

## 課堂練習的回答

### 01 / 先看單執行緒：這不是多執行緒專屬問題

小測驗：Lambda 何時讀取被捕獲的外部變數 i？

答：實際執行 Lambda 時才讀取最新數值。

### 02 / 換成並行迴圈：為什麼 Task.Run 與 Thread 會重複印出 10？

因為 10 個背景工作全部共享同一個 i。

### 03 / 先預測，再執行

#### 預測題 A（單執行緒固定輸出）

答： 5 5 5 5 5

#### 預測題 B（並行不變量判斷）

答：0 到 9 恰好各出現一次，但先後順序不固定。

### 04 / 自己改一次

```csharp
const int jobCount = 6;
Task[] tasks = new Task[jobCount];

for (int i = 0; i < jobCount; i++)
{
    tasks[i] = Task.Run(() =>
    {
        // 直接捕獲（capture）變數 i，會導致執行讀取到的值都是最終結果
        Console.WriteLine($"Job #{i} 執行完成");
    });
}

// 等待所有任務完成後才輸出總結
Task.WaitAll(tasks);
```

修正：

```csharp
const int jobCount = 6;
Task[] tasks = new Task[jobCount];

for (int i = 0; i < jobCount; i++)
{
    int id = i;
    tasks[i] = Task.Run(() =>
    {
        Console.WriteLine($"Job #{id} 執行完成");
    });
}

// 等待所有任務完成後才輸出總結
Task.WaitAll(tasks);
```

## 合上教材，用自己的話說

為什麼 for 迴圈裡的 Task.Run 會全部印出同一個值？

答：因為 10 個背景工作都是捕獲同一個變數 i，執行時讀取到的值都是最終結果。

> 講師補充：
> 在單執行緒延遲呼叫（例如 `List<Action>` 等迴圈結束再跑）的確必然都是最終結果（5）。
> 在並行環境（Task.Run／Thread）更精確的說法是「讀到該任務實際執行那一刻 i 的最新值」——因為 for 迴圈極快跑完，大多數時候會全部撞到最終值 10，但偶爾背景執行緒跑得夠快，也會讀到迴圈跑到一半的數字並產生局部重複（就像 Thread 示範常見的 1 1 2 3 4 6 6 ...）。這個「讀取時機交錯」的直覺，剛好會銜接到後面單元 03 的 Race Condition。

---

加上 var temp = i; 解決了什麼、又沒有解決什麼？

答：在 for 迴圈區域的變數 temp 是每一迴圈的獨立變數，所以每一個背景工作都是捕獲不同的 temp 變數，因此不會重複印出同一個值。但是背景工作不保證執行順序，所以印出的值順序不固定。
