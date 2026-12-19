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
```

### 從 repo 根目錄執行

```powershell
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01
dotnet run --project .scratch/20261218-concurrency-basics/course/sample/ConcurrencyBasicsTutorial -- 01-answer
```

## 可用選項

| 選項 | 對應單元 | 說明 |
|---|---|---|
| （省略） | 預設入口 | 執行 `01` |
| `01` | 單元 01：捕獲變數 | 單執行緒閉包對照、`Task.Run` 與 `Thread` 迴圈陷阱與修正 |
| `01-answer` | 單元 01 修改練習參考解 | 使用區域暫存變數修正 6 筆並行派發工作 |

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
