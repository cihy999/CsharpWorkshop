# 單元 02：四種「並行」差在哪？上下文切換為什麼會打斷流程？

> 互動短課程入口：[0001-concurrency-models-and-context-switching.html](lessons/0001-concurrency-models-and-context-switching.html) ｜ 速查頁：[concurrency-models-and-context-switching.html](reference/concurrency-models-and-context-switching.html) ｜ 示範專案：[ConcurrencyBasicsTutorial](../sample/ConcurrencyBasicsTutorial/README.md)

## 主要問題

我們常把多執行緒、平行處理、`async/await` 與響應式程式設計都叫成「並行」，它們到底差在哪裡？又為什麼工作一多、核心數有限時，原本順著寫的程式會在中途被切走？

## 一句話先講結論

**並行（Concurrency）是「同一時間段內處理多件事」的總稱**，依工作是在「消耗 CPU 運算」、「等待外部 I/O」還是「回應連續事件流」分成四種模型；而當活躍執行緒多過可用 CPU 核心時，作業系統會透過**時間切片與上下文切換**輪流分配 CPU，導致任何一段未受保護的步驟都可能做到一半被強制暫停、讓別條執行緒插隊。

## 1. 先判準：CPU 密集 vs I/O 密集

在選並行模型前，Microsoft Learn 建議先問自己兩個問題：

1. **這段程式主要在「等外部回應」嗎？**（資料庫查詢、HTTP API、磁碟讀寫）
   - 是 → **I/O 密集（I/O-bound）**。CPU 大部分時間其實很閒，重點是「等待期間不要佔著執行緒發呆」。
2. **這段程式主要在「做大量運算」嗎？**（影像縮圖／壓縮、影片轉檔、密碼學雜湊、大陣列統計）
   - 是 → **CPU 密集（CPU-bound）**。瓶頸在運算力本身，重點是「把工作分給多顆核心一起算」。

## 2. .NET 四大並行模型地圖

| 模型 | 核心機制 | 適用負載 | 典型情境 | 本課程定位 |
|---|---|---|---|---|
| **多執行緒（Multi-threading）** | 在同一行程內由多條執行緒推進多項工作（現代 .NET 以 **ThreadPool** 重複利用執行緒為主，避免直接大量 `new Thread`） | 一般並行／背景工作 | 同時推進多個獨立背景任務 | 本課程核心基礎（`Task.Run` 預設使用 ThreadPool） |
| **平行處理（Parallel Processing）** | 多執行緒的子集，把大型計算拆分到多顆 CPU 核心達成**真平行** | **CPU 密集** | 批次影像壓縮、大量科學或矩陣運算 | 與多執行緒共用執行緒與同步規則 |
| **非同步程式設計（Asynchronous Programming）** | 以 `Task`／`Task<T>` 搭配 `async/await`，等待 I/O 期間釋放執行緒給其他工作 | **I/O 密集** | 查詢資料庫、呼叫外部 Web API、讀寫檔案 | **本單元僅做概念定位**；狀態機與實作留待後續課程 |
| **響應式程式設計（Reactive Programming）** | 以推播（push-based）事件流（如 `IObservable<T>` / Rx.NET）持續回應不規則到達的資料 | **持續事件流** | 即時股價推播、感測器串流、遊戲事件流 | 本單元僅做概念定位 |

> **不要漏掉第零種選項——單執行緒：** 小型本地計算、讀取少量設定檔或單純循序流程，**直接用單執行緒最快也最安全**。

## 3. 有限核心、時間切片與上下文切換

一台電腦的邏輯處理器數是有限的（在 .NET 中可透過 `Environment.ProcessorCount` 查詢；在容器或受 CPU 親和性限制的環境下，該值還會反映行程實際可用的上限），而且這些核心還得同時服務作業系統與其他背景程式。

當同時想執行的工作超過可用核心數時，作業系統排程器會做兩件事：

1. **時間切片（Time Slicing）**：把 CPU 時間切成很短的時間片，輪流分給不同執行緒，在單核心上也能營造「同時推進」的視覺效果（假平行／交錯執行）。
2. **上下文切換（Context Switching）**：把目前執行緒的狀態（CPU 暫存器、堆疊指標等上下文）存起來，換另一條執行緒上場，之後再把原本的狀態還原回來繼續跑。

這件事帶來兩個直接後果：

- **額外效能成本**：每次上下文切換都要消耗 CPU 週期，並容易造成 CPU 快取失效（cache miss）。無節制建立大量執行緒搶少數核心，吞吐量反而會下降。
- **流程會在中途被打斷**：執行緒 A 可能才剛做完「步驟 1」，還沒做到「步驟 2」，時間片就用完被切走，換執行緒 B 上場。**如果 A 和 B 同時在改同一份共享資料，這正是下一課「競態條件（Race Condition）」的導火線。**

## 4. 實際觀察：核心數與超額工作的步驟交錯

我們用 `Environment.ProcessorCount` 查本機邏輯處理器數，接著啟動 `processorCount + 2` 個 `Task.Run` 工作，每個工作拆成 3 個步驟並印出 `Environment.CurrentManagedThreadId`（取得目前受管理執行緒 ID 的高效能 API）：

```csharp
int processorCount = Environment.ProcessorCount;
int workerCount = processorCount + 2;
Task[] tasks = new Task[workerCount];

for (int i = 0; i < workerCount; i++)
{
    int workerId = i; // 承接單元 01：避免閉包捕獲同一個 i
    tasks[i] = Task.Run(() =>
    {
        for (int step = 1; step <= 3; step++)
        {
            Console.WriteLine($"Worker #{workerId:D2} | Step {step}/3 | Thread #{Environment.CurrentManagedThreadId:D2}");
            Thread.SpinWait(50_000);
            Thread.Yield();
        }
    });
}
Task.WaitAll(tasks);
```

觀察輸出時，請明確區分：

- **必然成立（不變量）**：每個 Worker 都完整跑完 `Step 1 → Step 2 → Step 3`（同一個 Worker 內部順序不會顛倒），全部總步驟數為 `workerCount * 3`。
- **非決定性觀察**：不同 Worker 的步驟會**彼此交錯**（某個 Worker 還沒印出 Step 2，畫面上就插入其他 Worker 的 Step 1），且分配到的 `Thread #` 每次執行都可能不同。

在 `course/sample/ConcurrencyBasicsTutorial` 目錄執行：

```powershell
dotnet run -- 02
```

或從 repo 根目錄執行：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 02
```

## 5. 導入並行的架構代價

單執行緒程式雖然一次只能做一件事，但它有一個極大的好處：**不會出現競態條件（Race Condition），也不會出現死結（Deadlock）**。

引入多執行緒與並行就像引入分散式架構一樣，必然伴隨額外成本：
- 上下文切換與記憶體（每條執行緒都有堆疊空間）開銷。
- 必須盤點共享狀態並付出鎖定／同步與除錯成本（這正是單元 03～06 的主題）。

**實務原則**：只有在確實存在 CPU 瓶頸或 I/O 等待瓶頸、且單執行緒無法滿足回應性或吞吐量需求時，才導入對應的並行模型。

## 6. 修改練習與檢核

請開啟互動短課程 [0001-concurrency-models-and-context-switching.html](lessons/0001-concurrency-models-and-context-switching.html#change) 完成情境判別、不變量預測、修改練習與解釋題；可執行參考解指令為：

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 02-answer
```

## 補充閱讀（不屬於本單元必學範圍）

- `DOTNET_PROCESSOR_COUNT` 環境變數：在容器化或壓力測試時，可覆寫 .NET 執行階段偵測到的 `Environment.ProcessorCount`。
- `Thread.Yield()` 與 `SpinWait`：`Thread.Yield()` 只用來提示作業系統可先讓同核心上其他就緒執行緒執行（本課僅用於穩定重現交錯觀察，實務上不應拿它來保證執行順序）。
