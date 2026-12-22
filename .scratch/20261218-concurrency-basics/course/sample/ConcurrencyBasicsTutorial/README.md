# ConcurrencyBasicsTutorial

「並發基礎與鎖定安全」課程的共用 `net10.0` Console 示範專案（使用明確的 `Program` 類別與 `static void Main(string[] args)`）。

## 執行方式

### 從專案目錄執行

先切換至本專案資料夾：

```powershell
cd .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial
```

執行預設入口（等同單元 `01`）或指定單元選項：

```powershell
dotnet run
dotnet run -- 01
dotnet run -- 01-answer
dotnet run -- 02
dotnet run -- 02-answer
dotnet run -- 03
dotnet run -- 03-answer
dotnet run -- 04
dotnet run -- 04-answer
dotnet run -- 05
dotnet run -- 05-answer
dotnet run -- 06
dotnet run -- 06-exercise
dotnet run -- 06-answer
```

### 從 repo 根目錄執行

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01-answer
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 02
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 02-answer
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 03
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 03-answer
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 04
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 04-answer
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 05
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 05-answer
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 06
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 06-exercise
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 06-answer
```

## 可用選項

| 選項 | 對應單元 | 說明 |
|---|---|---|
| （省略） | 預設入口 | 執行 `01` |
| `01` | 單元 01：捕獲變數 | 單執行緒閉包對照、`Task.Run` 與 `Thread` 迴圈陷阱與修正 |
| `01-answer` | 單元 01 修改練習參考解 | 使用區域暫存變數修正 6 筆並行派發工作 |
| `02` | 單元 02：並行模型與上下文切換 | 查詢邏輯處理器數、超額工作交錯觀測與四大並行模型對照 |
| `02-answer` | 單元 02 修改練習參考解 | 將 6 筆工作拆成 3 個分段步驟並印出執行緒 ID 觀察交錯 |
| `03` | 單元 03：競態條件與臨界區段 | 純讀取 vs 共享計數器 `count++` 遺失更新、轉帳 `IsDone` 重複扣款重現與臨界區段盤點 |
| `03-answer` | 單元 03 修改練習參考解 | 調整並行請求數與延遲參數以穩定重現 Check-Then-Act 競態條件並標示臨界區段邊界 |
| `04` | 單元 04：`lock` 與鎖定反模式 | 以 `private readonly object` 修正計數器與轉帳案例、實例鎖 vs 靜態鎖對照、字串留用池與 `lock(this)` 外部干擾實測 |
| `04-answer` | 單元 04 修改練習參考解 | 將誤用 `lock(this)` 與 `lock("reward-total")` 的領獎金庫改寫為私有 `readonly` 實例鎖與靜態鎖，驗證不受外部鎖定干擾且計數精準 |
| `05` | 單元 05：`Monitor` 與 `.NET 9/10` `Lock` | 對照 `Monitor.Enter(..., ref lockTaken)` 與 `lock (object)` 的例外釋放，並實測 `.NET 10` `System.Threading.Lock` 的 `lock`、`EnterScope()`、`TryEnter` 與 `IsHeldByCurrentThread` |
| `05-answer` | 單元 05 修改練習參考解 | 將傳統 `object` 鎖庫存服務升級為 `.NET 10` `System.Threading.Lock`，驗證 `lock`／`EnterScope()` 互通、例外自動釋放與 `TryEnter` 逾時保護 |
| `06` | 單元 06：Deadlock 與整合實戰 | 對照長短臨界區耗時、可安全退出的雙鎖 Deadlock 逾時偵測與固定加鎖順序解法，以及綜合實戰（迴圈捕獲變數＋一次性領獎 `object`／`.NET 10` `Lock` 修正對照） |
| `06-exercise` | 單元 06 修改練習起手式 | 獨立檔案 `DeadlockAndIntegrationExercise.cs`，含 `TODO 1～4` 四個待修地雷與 2 秒 Deadlock 逾時保護，供學生動手修改並驗證 |
| `06-answer` | 單元 06 修改練習參考解 | 一次修補雙向玩家交易中的迴圈捕獲變數、固定加鎖順序、短臨界區與 `.NET 10` `System.Threading.Lock`，驗證無 Deadlock 且餘額守恆 |
| `06-answer` | 單元 06 修改練習參考解 | 一次修補雙向玩家交易中的迴圈捕獲變數、固定加鎖順序、短臨界區與 `.NET 10` `System.Threading.Lock`，驗證無 Deadlock 且餘額守恆 |

## 範例預期輸出特徵（單元 01）

- **單執行緒對照（固定輸出）**：
  - 未複製：`5 5 5 5 5`
  - 修正版：`0 1 2 3 4`
  - `foreach` 對照：`0 1 2 3 4`
- **並行示範（非決定性順序）**：
  - 陷阱版（直接捕獲 `i`）：經常出現多個 `10` 或重複數字，實際數值視排程時機而定。
  - 修正版（`int temp = i;`）：`0` 到 `9` **恰好各出現一次**，但輸出順序由 `TaskScheduler`／OS 排程決定，每次執行可能不同。
- **修改練習參考解（`01-answer`）**：
  - 印出 `Job #0` 至 `Job #5` 各一次（順序不固定），最後印出全部 6 筆工作完成訊息。

## 範例預期輸出特徵（單元 02）

- **環境資訊（依執行機器而定）**：
  - 印出本機邏輯處理器數（`Environment.ProcessorCount`）與主執行緒 ID（`Environment.CurrentManagedThreadId`）。
- **超額分段工作交錯示範（`02`）**：
  - **必然成立（不變量）**：共啟動 `Environment.ProcessorCount + 2` 個工作，每個工作必然依序完成 `Step 1/3 -> Step 2/3 -> Step 3/3`（總步驟數為工作數 × 3），且最後印出統計摘要與四大模型情境對照表。
  - **非決定性觀察**：不同 Worker 的步驟會彼此交錯出現（某個工作做到 Step 1 或 Step 2 時，畫面上會插進其他工作的步驟），且各步驟分配到的 `Thread #` 與實際動用的執行緒數每次執行可能不同。
- **修改練習參考解（`02-answer`）**：
  - **必然成立（不變量）**：印出 `Environment.ProcessorCount`，並輸出 `Job #0` 至 `Job #5` 各自完整的 `Step 1/3`、`Step 2/3`、`Step 3/3`（共 18 筆步驟輸出），每個 Job 內部步驟順序必為 `1 -> 2 -> 3`。
  - **非決定性觀察**：跨 Job 的步驟交錯順序與 `Thread #` 每次執行可能不同。

## 範例預期輸出特徵（單元 03）

- **純讀取 vs 共享計數器 `count++`（`03` 示範 1）**：
  - **必然成立（不變量）**：純讀取常數檢查必為 `True`；4 條任務各累加 100,000 次（預期 400,000）的實際結果必然 `<= 400,000`。
  - **非決定性觀察**：在多核心環境下通常會明顯小於 `400,000`（出現數萬至數十萬次遺失更新），實際數值每次執行可能不同。
- **轉帳重複扣款重現（`03` 示範 2）**：
  - **必然成立（不變量）**：3 筆並行請求全部結束後，最終 `IsDone` 必為 `True`。
  - **非決定性觀察**：因檢查 `if (!IsDone)` 與寫回 `IsDone = true` 之間有 50 ms 模擬延遲，在一般多核心開發機上會穩定觀察到多條執行緒同時讀到 `IsDone == false`，造成實際轉帳次數為 `3` 次（大於預期的 `1` 次），且請求完成順序與 `Thread #` 每次可能不同。
- **修改練習參考解（`03-answer`）**：
  - **必然成立（不變量）**：印出 4 筆請求的追蹤紀錄與最終 `IsDone = True`，每筆請求讀到的唯讀金額必一致為 `NT$500`。
  - **非決定性觀察**：搭配 4 條並行請求與 50 ms 延遲，通常會觀察到全部 4 條請求都讀到 `IsDone=False` 並重複轉帳 4 次（總金額 `NT$2,000`），實際交錯順序與 `Thread #` 每次可能不同。

## 範例預期輸出特徵（單元 04）

- **加鎖後的計數器與轉帳案例（`04` 示範 1）**：
  - **必然成立（不變量）**：計數器實際結果必精準等於 `400,000`（遺失更新 `0` 次）；連續 3 輪轉帳中，每一輪實際轉帳次數必精準為 `1` 次（共 `NT$1,000`）且最終 `IsDone = True`。
  - **非決定性觀察**：每一輪哪一個 `請求 #` 與 `Thread #` 最先搶到鎖、其餘請求排隊的順序每次可能不同。
- **實例鎖 vs 靜態鎖對照（`04` 示範 2）**：
  - **必然成立（不變量）**：`orderA` 與 `orderB` 各自轉帳次數必為 `1`，全站靜態總轉帳次數必精準為 `2`。
- **反模式實測（`04` 示範 3）**：
  - **必然成立（不變量）**：`object.ReferenceEquals(ModuleAlpha.LockKey, ModuleBeta.LockKey)` 必為 `True`；`object.ReferenceEquals(typeof(SafeTransaction), typeof(SafeTransaction))` 必為 `True`；`lock(this)` 示範中 `account.Deposit(100)` 必被迫等待外部鎖釋放（耗時明顯接近或超過 250 ms），最終餘額為 `100`。
- **修改練習參考解（`04-answer`）**：
  - **必然成立（不變量）**：`vaultA` 與 `vaultB` 發放次數必各為 `1`、`IsClaimed = True`，靜態 `TotalClaimedCount` 必精準為 `2`；且內部 8 筆領獎流程不因外部持有 `lock(vaultA)` 200 ms 而卡死或被迫等待滿 200 ms。

## 範例預期輸出特徵（單元 05）

- **例外釋放鎖對照（`05` 示範 1）**：
  - **必然成立（不變量）**：手動 `Monitor.Enter(locker, ref lockTaken)` + `try/finally` 與傳統 `lock (object)` 在第 1 筆請求於臨界區內拋出例外後，皆必釋放鎖讓第 2、3 筆後續請求順利完成，實際成功數必各為 `2`，且鎖內 `Monitor.IsEntered` 必為 `True`。
  - **非決定性觀察**：請求 `#2` 與 `#3` 的完成順序與 `Thread #` 每次可能不同。
- **`.NET 10` `System.Threading.Lock` 與 `EnterScope()`（`05` 示範 2）**：
  - **必然成立（不變量）**：2 條使用 `lock (_lock)` 與 2 條使用 `using (_lock.EnterScope())` 的任務共用同一把 `Lock`，累加結果必精準為 `200,000`（遺失更新 `0` 次）；鎖內 `IsHeldByCurrentThread` 必為 `True`、鎖外必為 `False`；於 `EnterScope()` 內拋出例外後鎖必自動釋放，後續執行緒累加後必精準為 `200,001`。
- **`TryEnter` 非阻塞與逾時嘗試（`05` 示範 3）**：
  - **必然成立（不變量）**：背景執行緒持有鎖 200 ms 期間，主執行緒立即 `TryEnter()` 與 `TryEnter(40 ms)` 必回傳 `False`；`TryEnter(400 ms)` 必在釋放後成功回傳 `True`，於 `finally` 呼叫 `Exit()` 後 `IsHeldByCurrentThread` 必回到 `False`。
- **修改練習參考解（`05-answer`）**：
  - **必然成立（不變量）**：4 條並行補貨任務完成後庫存必精準為 `200,000`；非法負數補貨拋出 `ArgumentOutOfRangeException` 後鎖必自動釋放（`IsLockHeldByCurrentThread=False`）；盤點持有鎖期間 `TryReserve(10, timeoutMs: 30)` 必回傳 `False`，盤點結束後 `TryReserve(10, timeoutMs: 400)` 必回傳 `True`，最終庫存必精準為 `199,990`。

## 範例預期輸出特徵（單元 06）

- **長短臨界區耗時對照（`06` 示範 1）**：
  - **必然成立（不變量）**：1A（鎖內做 60 ms 準備）與 1B（準備移出鎖外）完成筆數皆必為 `4` 筆，且 1B 總耗時顯著低於 1A（1A 被迫串行化通常 ≥ 240 ms，1B 鎖外並行通常約 60～100 ms）。
- **雙鎖 Deadlock 安全逾時重現 vs 固定加鎖順序（`06` 示範 2）**：
  - **必然成立（不變量）**：2A 中兩條相反順序加鎖的任務必在 `300 ms` 逾時偵測到互等並安全退出（`taskAB 逾時=True`、`taskBA 逾時=True`），絕不卡死終端機；2B 改採依 `Id` 由小到大加鎖後，雙向轉帳必全部完成且最終餘額必精準為 `A=950`、`B=1,050`、總額守恆為 `2,000`。
- **綜合實戰前後對照（`06` 示範 3）**：
  - **非決定性觀察（3A Before）**：迴圈直接捕獲 `i` 常印出重複或超出範圍的編號（如多個 `6`），且未加鎖的 Check-Then-Act 在多核心環境下常造成重複發放（`ClaimCount > 1`、`Balance > 500`）。
  - **必然成立（3B After `object` 與 3C After `.NET 10` `Lock`）**：排序後的請求編號必精準為 `[0, 1, 2, 3, 4, 5]`（各一次），實際發放次數必精準為 `1` 次、餘額必為 `500` 金幣且 `IsClaimed=True`。
- **修改練習參考解（`06-answer`）**：
  - **必然成立（不變量）**：6 筆雙向轉帳必全部無 Deadlock 完成（`CompletedTransfers = 6`），排序後請求編號必為 `[0, 1, 2, 3, 4, 5]`，`Alice` 與 `Bob` 餘額皆必為 `1,000`、總額守恆為 `2,000`。
