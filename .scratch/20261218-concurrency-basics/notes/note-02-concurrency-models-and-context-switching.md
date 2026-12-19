# 課堂筆記 02: 四種「並行」差在哪？上下文切換為什麼會打斷流程？

## 課堂練習的回答

### 01 / 先分清 CPU 密集與 I/O 密集，再對號入座四種並行模型

小測驗 1：批次將 5,000 張高解析度照片進行縮圖與壓縮，最符合哪種負載與模型？

答：CPU 密集運算，適合平行處理善用多顆核心。

### 02 / 核心數有限、時間切片與上下文切換

小測驗 2：當活躍執行緒遠超過 CPU 核心數時，頻繁上下文切換會帶來什麼結果？

答：消耗額外週期並可能在中途打斷流程。

### 03 / 先預測與分類，再執行觀察

#### 預測題 A（交錯行為的不變量判斷）

啟動 6 筆 Task.Run 工作（各含 Step 1、Step 2、Step 3）並以 Task.WaitAll 等待，哪一項結果「必然成立」？

答：每個 Job 必依序完成三步但跨 Job 順序不固定。

#### 預測題 B（四種情境選型）

| 情境 | 適合模型 |
| --- | --- |
| 批次將上千張圖片縮圖與壓縮 | P（平行處理） |
| 查詢外部資料庫並呼叫付款 Web API | A（非同步程式設計） |
| 持續接收即時股價推播與遊戲事件流 | R（響應式程式設計） |
| 啟動時讀取 3 個本機設定值並計算總和 | S（單執行緒） |

### 04 / 自己改一次

```csharp
public static void RunExercise()
{
    Console.WriteLine("=== 單元 02 修改練習：將工作拆為分段步驟以觀測交錯 ===");
    Console.WriteLine($"邏輯處理器數（Environment.ProcessorCount）：{Environment.ProcessorCount}");

    const int jobCount = 6;
    const int stepsPerJob = 3;
    Task[] tasks = new Task[jobCount];

    for (int i = 0; i < jobCount; i++)
    {
        int jobId = i;
        tasks[i] = Task.Run(() =>
        {
            for (int step = 1; step <= stepsPerJob; step++)
            {
                int threadId = Environment.CurrentManagedThreadId;
                Console.WriteLine($"Job #{jobId} | Step {step}/{stepsPerJob} | Thread #{threadId:D2}");

                Thread.SpinWait(30_000);
                Thread.Yield();
            }
        });
    }

    Task.WaitAll(tasks);
    Console.WriteLine($"全部 {jobCount} 筆工作皆已完成 3 個步驟（共 {jobCount * stepsPerJob} 筆輸出；同一 Job 維持 1->2->3，跨 Job 交錯順序不固定）。");
}
```

### 合上教材，用自己的話說

四種並行模型各自適合什麼場景？

答：

| 並行模型 | 場景 |
| --- | --- |
| 多執行緒（Multi-threading） | 同時推進多項獨立的背景工作或運算，例如背景報表產製、多組獨立資料處理，把工作交給 ThreadPool 重複利用執行緒執行。 |
| 平行處理（Parallel Processing） | 大量影像壓縮 |
| 非同步程式設計（Asynchronous） | 等待資料庫或網路回應 |
| 響應式程式設計（Reactive） | 介面的按鈕事件（OnClicked） |

---

當工作數超過核心數時，時間切片與上下文切換會造成什麼現象？

答：**某條執行緒在一個流程還沒跑完之前，就可能被強制暫停切走**（例如剛檢查完條件、還沒更新狀態就被換下場），同時每次切換還會消耗 CPU 週期與造成快取失效。

---

為什麼不該把所有程式都改成多執行緒？

答：除了 CPU 效能層面的考量，還有**單執行緒不會有競態條件（Race Condition）與死結（Deadlock）**。引入多執行緒就必須付出盤點共享狀態、加鎖與除錯非決定性 bug 的維護成本，因此沒有實測瓶頸時，維持單執行緒是最單純安全的選擇。
