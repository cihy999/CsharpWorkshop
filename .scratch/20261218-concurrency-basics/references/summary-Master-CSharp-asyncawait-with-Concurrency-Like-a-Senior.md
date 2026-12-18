# 影片摘要：Master C# async/await with Concurrency Like a Senior

## 💡 第一部分：核心價值

本片系統性釐清 .NET 中**並行（Concurrency）**的四大實現模型，並透過反組譯揭開 C# `async/await` 底層的**非同步狀態機**運作原理。核心結論在於：依任務屬性區分 **CPU 密集**與 **I/O 密集**，並理解 `async/await` 並非「開新執行緒」，而是交由編譯器狀態機與作業系統協作釋放執行緒資源。

---

## 🔍 第二部分：深度解析

### 🧠 模組一：並行架構與四大類型辨析 [01:26–14:43]

- **並行（Concurrency）**是同一時間處理多項工作的架構概念，旨在提升系統回應性與吞吐量 [01:26]
- **多執行緒（Multi-threading）**：在單一處理程序中建立多條執行緒，於單核心上透過時間切片與**上下文切換**營造假平行；現代開發應使用 **ThreadPool** 而非直接實例化 `Thread` [03:43–06:12]
- **平行處理（Parallel Processing）**：多執行緒的子集，利用多顆 CPU 核心達成**真平行**，專治 **CPU 密集型**任務 [07:01–09:13]
- **非同步程式設計（Asynchronous Programming）**：透過 `Task` / `Task<T>` 處理資料庫、網路、檔案等 **I/O 密集型**操作，避免阻塞主執行緒或請求執行緒 [09:35–12:30]
- **響應式程式設計（Reactive Programming）**：針對不規則、持續發生的非同步事件流作出反應 [13:00–14:43]

### 🛠️ 模組二：`async/await` 的演進與寫作規範 [15:00–24:10]

- **語法演進**：從同步阻塞（V1）、手動以 `Task.Factory.StartNew` 搭配 `GetAwaiter().OnCompleted` 註冊回呼（V2），演進為以**類同步語法**撰寫的 `async/await`（V3），大幅提升可讀性 [16:49–23:54]
- **回傳型別原則**：除 UI 事件處理程序外，一般非同步方法一律使用 **`async Task`** 或 **`async Task<T>`**，避免使用 `async void` [21:55]

### ⚙️ 模組三：編譯器底層——非同步狀態機 [25:00–36:58]

- **設計模式**：透過 dotPeek 反組譯可見編譯器自動產生實作 `IAsyncStateMachine` 的類別，結合 **State** 與 **Builder**（`AsyncTaskMethodBuilder`）設計模式運作 [27:40–28:41]
- **狀態流轉**：初始狀態為 **`-1`**，由 `Builder.Start()` 首次觸發 `MoveNext()`；若 `Awaiter.IsCompleted` 為 `false`，則將狀態改為 **`0`** 並透過 `AwaitUnsafeOnCompleted` 排程，待完成後再次呼叫 `MoveNext()` 執行 `await` 之後的接續程式碼（Continuation）[29:11–36:39]

### 🔄 模組四：執行緒切換與作業系統協作 [37:48–42:55]

- **同步起點與掛起**：`await` 之前的程式碼在呼叫端執行緒同步執行；遇見未完成的 `await` 時暫停並歸還控制權給 Runtime，由**作業系統層級**監控 I/O 進度，完成後再由 Runtime 排程接續執行 [37:48–42:45]
- **無執行緒切換特例**：若等待的任務已完成（例如 `Task.FromResult`），狀態機不會觸發第二次 `MoveNext()`，全程維持在原執行緒執行 [39:26–40:54]

---

## ✅ 第三部分：實踐建議

| 項目 | 內容 |
|---|---|
| ⚔️ 行動 1 | 依工作負載選對模型：CPU 密集運算交給多執行緒／平行處理（`ThreadPool` / TPL）；資料庫、API 與檔案讀寫等 I/O 操作一律採用 `async/await` |
| 🛡️ 行動 2 | 寫完非同步方法後用 **dotPeek** 等反組譯工具觀察狀態機與 `MoveNext()` 流程，徹底釐清執行緒切換行為 |
| 👥 適合對象 | 已具備 C# 基礎語法，想釐清 Concurrency / Parallelism / Async 差異並深入理解 `async/await` 底層機制的初、中階 .NET 開發者 |
