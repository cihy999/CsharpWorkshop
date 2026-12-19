# 04: 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？

Status: resolved
Category: enhancement

**What to build:** 完成單元 04 的教材、示範、互動短課程與速查頁，講解獨佔鎖定與 `lock` 保護臨界區段，用 `lock` 修正單元 03 的轉帳與計數器案例，並拆解鎖定物件的三大反模式與實例鎖／靜態鎖選擇。

Blocked by: 03

**相依課程 Ticket：** [03](03-race-condition-and-critical-section.md)

## 目標

能使用私有的 `readonly object` 與 `lock` 正確保護臨界區段，區分實例鎖與靜態鎖的保護範圍，並能說明 `lock(this)`、`lock(typeof(...))` 與 `lock("string")` 為何危險。

## 先備知識

單元 03 的 Race Condition 成因、轉帳 `IsDone` 案例與臨界區段界定。

## 講解範圍

- 獨佔鎖定（Exclusive Locking）概念與非獨佔鎖定的簡要定位（細部留待後續課程）。
- 用 `lock (locker)` 保護「檢查 `IsDone` → 執行轉帳 → 設為 `true`」與共享計數器，觀察其他執行緒排隊等待與結果恢復一致。
- 鎖定物件的生命週期與範圍：`private readonly object`（每個實例一把鎖，保護實例狀態）vs `private static readonly object`（整個型別共用一把鎖，保護靜態／全域狀態），以及為何必須是 `readonly`（避免中途換掉參考導致鎖不同物件）。
- 三大反模式與成因：
  - `lock (this)`：外部程式碼可取得同一實例參考並加鎖，導致干擾或 Deadlock。
  - `lock (typeof(MyClass))`：`Type` 物件在行程中全域共用。
  - `lock ("literal")`：受 .NET 字串留用池（String Intern Pool）影響，不同類別寫相同字串常值其實鎖到同一個物件。

## 示範

1. 以 `private readonly object` + `lock` 修正單元 03 的轉帳與計數器範例，驗證多次執行下轉帳只發生一次、計數器精準達標。
2. 示範字串留用池（`object.ReferenceEquals("my-lock", "my-lock")`）與 `lock(this)` 遭外部程式碼同步鎖定干擾的最小可觀測範例。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含反模式診斷解釋題、實例鎖 vs 靜態鎖行為預測題，以及將一段誤用 `lock(this)`／`lock("key")` 的程式改寫為正確私有鎖的修改練習。

## Acceptance criteria

- [x] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `04` 與 `04-answer`，可建置並驗證加鎖後的不變量（僅轉帳一次、計數精準）。
- [x] 單元 04 教材、HTML 短課程與速查頁集中於 `course/04-lock-and-antipatterns/`，沿用 `course/assets/`。
- [x] 清楚說明三大反模式、實例鎖 vs 靜態鎖與 `readonly` 的必要性。
- [x] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [x] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [x] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 04 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Answer

- **驗收日期**：2026-12-19
- **結案結果**：全數 6 項驗收條件通過，單元 04 於 `.scratch/20261218-concurrency-basics/` 結案（正式歸檔與知識庫索引更新留由 [Ticket 07](07-publish-course.md) 統一處理）。
- **主要產出**：
  - 共用 `net10.0` Console 專案擴充：[LockAndAntipatterns.cs](../course/sample/ConcurrencyBasicsTutorial/LockAndAntipatterns.cs)、[Program.cs](../course/sample/ConcurrencyBasicsTutorial/Program.cs)、[README.md](../course/sample/ConcurrencyBasicsTutorial/README.md)（支援 `04`、`04-answer` 與預設入口）
  - 單元 04 教材：[lock-and-antipatterns.md](../course/04-lock-and-antipatterns/lock-and-antipatterns.md)、互動短課程 [0001-lock-and-antipatterns.html](../course/04-lock-and-antipatterns/lessons/0001-lock-and-antipatterns.html)、速查頁 [lock-and-antipatterns.html](../course/04-lock-and-antipatterns/reference/lock-and-antipatterns.html)、[RESOURCES.md](../course/04-lock-and-antipatterns/RESOURCES.md)
- **驗證證據**：
  - **建置與程式執行（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`04` 與 `04-answer`。實測示範 1A 加鎖計數器精準為 `400,000`（遺失更新 `0` 次）；示範 1B 連續 3 輪轉帳每輪均精準轉帳 `1` 次（`NT$1,000`、`IsDone = True`）；示範 2 `orderA`／`orderB` 各轉帳 `1` 次、靜態總筆數 `2`；示範 3 跨類別相同字串常值與 `typeof(...)` 之 `object.ReferenceEquals` 皆為 `True`，且 `lock(this)` 遭外部鎖定 250 ms 時內部 `Deposit(100)` 被迫等待約 `258～262 ms`；`04-answer` 驗證 `vaultA`／`vaultB` 各發放 `1` 次、`TotalClaimedCount = 2`，外部持有 `lock(vaultA)` 200 ms 期間內部 8 筆並行領獎僅耗時約 `32～38 ms`（不受外部干擾）。
  - **互動邏輯與連結（通過）**：Node.js 驗證 4 組測驗表單（3 組單選＋1 組 `I S X X` 鎖定選型與反模式診斷填空，共 19 項互動斷言）全數通過；7 份檔案共 23 處本機連結與錨點檢查全數有效。
  - **範圍與索引（通過）**：本單元維持暫存教材，未加入根目錄 `README.md` 正式索引；教材與 `MISSION.md` 之「備課完成（待驗收）」過時標記已同步修正。
- **驗證限制**：本輪未以自動化瀏覽器執行截圖／視覺排版檢查；HTML 頁面結構、互動邏輯與連結已透過腳本驗證，並已實際上課使用。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
- 2026-12-19：認領並完成單元 04 備課（狀態維持 `claimed`，尚未執行最後驗收結案）。
  - 已擴充共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（新增 `LockAndAntipatterns.cs`，更新 `Program.cs` 與 `README.md` 支援 `04` 與 `04-answer`），並於 `course/04-lock-and-antipatterns/` 建立單元 04 教材（`lock-and-antipatterns.md`、`lessons/0001-lock-and-antipatterns.html`、`reference/lock-and-antipatterns.html`、`MISSION.md`、`NOTES.md`、`RESOURCES.md`），沿用 `course/assets/`。
  - **建置與程式執行檢查（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`04` 與 `04-answer`。實測示範 1A 加鎖計數器精準達標 `400,000`（遺失更新 `0` 次）；示範 1B 連續 3 輪轉帳每輪均精準轉帳 `1` 次（`NT$1,000`、`IsDone = True`）；示範 2 `orderA`／`orderB` 各轉帳 `1` 次、靜態總筆數 `2`；示範 3 兩項 `object.ReferenceEquals` 皆為 `True`，且 `lock(this)` 遭外部鎖定 250 ms 阻塞實測等待約 `258～262 ms`；`04-answer` 驗證 `vaultA`／`vaultB` 各發放 `1` 次、`TotalClaimedCount = 2`，且外部持有 `lock(vaultA)` 200 ms 期間內部 8 筆領獎僅耗時約 `32～38 ms`（不受外部鎖定阻塞）。
  - **互動邏輯與本機連結檢查（通過）**：Node.js 驗證 `lessons/0001-lock-and-antipatterns.html` 全數 4 組測驗表單（3 組單選正誤／未作答＋1 組 `I S X X` 鎖定選型與反模式診斷填空，含空白／逗號／頓號／換行與大小寫容錯，共 19 項互動斷言）；檢查 7 份 HTML／Markdown 共 23 處本機連結與錨點全數有效。
  - **未執行項目**：本輪未在實際瀏覽器開啟 HTML 進行視覺排版與手動點擊檢查（待學生上課／最後驗收時確認）。本單元維持暫存教材，未加入根目錄 `README.md` 正式索引。
- 2026-12-19：依學生要求執行最後驗收，全數驗收條件通過，設為 `resolved` 並同步更新 [map.md](../map.md) 與教材過時狀態標記。
