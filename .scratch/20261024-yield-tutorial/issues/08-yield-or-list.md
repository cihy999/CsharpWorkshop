# 08: 何時選 yield，何時保存成 List？

Status: resolved
Category: enhancement

**What to build:** 對同一小型需求比較逐項提供、先建立 List 及 ToList 保存結果，讓讀者說明部分消費與重複使用時的差異。

Blocked by: 06, 07

**相依課程 Ticket：** 06：序列如何結束或提前停止？；07：為什麼再次列舉可能得到不同結果？

## 目標

依結果保存、消費方式與重複使用需求選擇 yield、List 或 ToList。

## 先備知識

06 的部分消費與提前停止；07 的重複列舉。

## 講解範圍

結果實體化、重複計算與基本成本前提；不製作效能基準專案，不以微小時間數字下普遍結論。

## 示範

比較只取第一項、完整列舉兩次與先 ToList 再走訪兩次的事件或計算次數；使用單純整數輸出解釋結果保存。

## 練習與解答

依只取部分結果、需多次使用固定結果等需求選擇寫法並解釋，再將 yield 消費方式改成先保存結果。

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答放在題目後的獨立區段。

## Acceptance criteria

- [x] 說明 ToList 會消費序列並建立結果集合，以實測計算次數支持比較。
- [x] 不將 IEnumerable 視為結果快取，不宣稱 yield 零配置或必定更快。
- [x] 區分保存輸出元素與深層複製來源物件；不將 List 快照敘述成通用深拷貝保證。
- [x] 本單元包含解釋題判準、實測預測題輸出與修改題參考解，三者與教材敘述一致。
- [x] 正式技術敘述以官方文件查證，記錄來源、適用版本及驗證日期。
- [x] 教材與範例沿用共用專案及主線筆記的組織；正式內容新增時同步維護查詢索引與連結，不將暫存文件列入正式索引。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生作答、能力或個人完成進度。狀態 ready-for-agent 表示規格可用，仍須先完成阻擋項目。

## Comments

- 2026-10-24：依學生確認的九張 Ticket 拆分與阻擋關係發布；尚未開始教材實作。
- 2026-12-05：阻擋項目 Ticket 06、07 均已 resolved；依學生要求準備第八單元，狀態設為 `claimed`。教材已備妥並完成製作檢查，尚未進行最後驗收，Ticket 維持進行中。
- 2026-12-10：教材與共用專案自 2026-12-05 製作檢查（`86b3712`）以來未變動；依學生要求完成最後驗收，所有條件通過，標為 `resolved`。本次不開始 Ticket 09、不執行正式歸檔。

## 製作紀錄

- 主線教材：[單元 8：何時選 yield，何時保存成 List？](../course/01-list-basics/yield筆記.md#unit-08)，接在單元 7 之後、原有回合事實筆記之前；單元 7 結尾補上往單元 8 的連結，開頭導覽與狀態說明同步更新。
- HTML 短課程：[0008-yield-or-list.html](../course/08-yield-or-list/lessons/0008-yield-or-list.html)；速查頁：[yield-or-list.html](../course/08-yield-or-list/reference/yield-or-list.html)。樣式與互動元件復用 `course/01-list-basics/assets/`，未修改共用元件；單元目錄另有 [MISSION](../course/08-yield-or-list/MISSION.md)、[NOTES](../course/08-yield-or-list/NOTES.md)、[RESOURCES](../course/08-yield-or-list/RESOURCES.md)。第七課導覽列（首尾）補上「下一課」。
- 示範程式：共用專案 [YieldTutorial](../course/01-list-basics/YieldTutorial/README.md) 新增 `YieldOrList.cs`，入口選項 `08`、`08-answer`；未另建專案，預設入口仍為 `01`。
- 示範設計：針對同一小型整數需求「將來源清單的每個整數乘以 10」，提供 `MultiplyByTenYield(List<int> source)` 與 `MultiplyByTenList(List<int> source)`，以靜態欄位 `computeCount` 比較計算次數。比較 1（只取第 1 項就 `break`）：`yield` 算 1 次、先建 `List<int>` 算 4 次；比較 2（完整走訪兩次）：直接對同一個 `yield` 序列走訪兩次算 8 次、先 `.ToList()` 保存再走訪兩次算 4 次（計算全發生在 `ToList()` 當下）；比較 3（`ToList()` 保存整數結果後修改來源 `mutableSource.Add(4)`）：走訪 `snapshot` 仍為 10、20、30，累計計算 3 次。
- 技術邊界：明確說明 `ToList()` 會立即消費序列並建立結果 `List<T>`；不將 `IEnumerable<T>` 視為結果快取，不宣稱 `yield` 零配置或必定更快，不以微小計時數字下普遍結論；明確區分保存輸出元素（本例為值型別 `int`）與深層複製來源物件（元素若是參考型別，`List<T>` 只複製參考，非通用深拷貝保證）。
- 練習：HTML 預測題以較短的 `AddOne` 實測 `A=0 B=3 S2 S3 S4 C=3`（於系統 TEMP 臨時專案以 `net10.0` 實測並刪除臨時目錄）；修改題將原本重複走訪 `MultiplyByTenYield(numbers)` 的消費端改為先呼叫 `.ToList()` 保存結果並讀取 `saved.Count` 與 `saved[0]`，參考解以 `08-answer` 執行（總和 60、第 2 次使用維持 10、20、30、累計計算 3 次）；解釋題附四點判準。
- 官方查證（2026-12-05，Microsoft Learn 當前版本，範例以 `net10.0` 驗證）：Iterators（`#choose-an-iterator-or-collection`）、`Enumerable.ToList<TSource>`、`List<T>(IEnumerable<T>)` 建構函式、CA1851、C# 規格 `15.16.6.1 Enumerable objects — General`；來源與用途列於 [RESOURCES](../course/08-yield-or-list/RESOURCES.md)。
- `teach` 參照指紋（`SKILL.md`、`MISSION-FORMAT.md`、`RESOURCES-FORMAT.md`）於 2026-12-05 核對，皆與相容性基準一致。

### 製作檢查結果（2026-12-05）

- 建置：`dotnet build --no-restore --disable-build-servers` 成功，0 警告、0 錯誤（SDK 11.0.100、`net10.0`）。
- 執行：從 repo 根目錄執行預設入口、`01`、`08`、`08-answer`，並在專案目錄執行 `08`；預設入口與 `01` 輸出相同，根目錄與專案目錄執行 `08` 輸出一致，`08` 與 `08-answer` 輸出與專案 README 及主線筆記的固定輸出區塊逐字比對一致；未知選項 `08-exercise` 以結束碼 1 結束，stderr 列出 16 個可用選項（不含練習選項）。
- 程式邏輯互動檢查：以 Node.js 載入 `0008-yield-or-list.html` 與實際 `course/01-list-basics/assets/quiz.js` 驗證 19 個情境（三題選擇題未作答與各選項共 12 個；預測題空白、換行、空格、大小寫與中英文標點混寫、少一行、值錯誤、順序錯誤共 7 個），回饋全部正確；HTML 中三個 `<details>` 皆無 `open` 屬性（預設收合）；三題選擇題選項均為 9 字，正解位置錯開為 `c`、`b`、`a`。
- 本機連結與錨點：以檔案系統檢查 9 份新增／修改文件，單元 8 相關本機連結（含 CSS／JS 引用）與 35 個錨點目標全部存在。
- 索引與個人筆記：根目錄 `README.md` 未加入暫存課程；`notes/note-*.md` 未變動；正式歸檔仍由 [Ticket 10](10-publish-course.md) 處理。
- 尚未驗證：真實瀏覽器渲染互動測試與視覺排版檢查（含 1024px／480px 視窗水平溢出與列印版面；沙盒環境無法啟動 Headless Edge），以及外部 Microsoft Learn 錨點 `id` 的直接網頁抓取查驗。

### 驗收重測（2026-12-10）

- 建置與執行：`dotnet build --no-restore --disable-build-servers` 成功，0 警告、0 錯誤（`net10.0`）。從 repo 根目錄重跑預設入口、`01`、`08`、`08-answer`，輸出與專案 README 及主線筆記的固定輸出區塊逐字一致；預設入口與 `01` 一致；於專案目錄執行 `dotnet run --no-build -- 08` 與根目錄輸出一致。未知選項 `08-exercise` 以結束碼 1 結束，輸出列出 16 個可用選項，不含練習選項。
- 既有驗證沿用：`git diff --stat 86b3712..HEAD` 確認教材與共用專案自 2026-12-05 製作檢查後均未變動（僅有個人課堂筆記新增與更新），製作檢查之 Node.js 19 個互動邏輯情境、三個 `<details>` 預設收合、9 份新增／修改文件之本機連結（含 CSS／JS 引用）與 35 個錨點目標皆維持適用。
- 過時敘述更新：同步更新主線筆記開頭的單元狀態，移除「第八單元教材已備妥、尚未結案」。

## Answer

驗收日期：2026-12-10（Asia/Taipei）。結論：第八單元教材工作完成。

| 驗收面向 | 結果與依據 |
|---|---|
| 建置與計算次數實測 | 共用專案建置成功，0 警告、0 錯誤（`net10.0`）。重跑預設入口、`01`、`08`、`08-answer` 與專案目錄 `08`，輸出與專案 README 及主線筆記固定輸出逐字一致；未知選項 `08-exercise` 以結束碼 1 結束並列出 16 個可用選項。`08` 實測展示比較 1（只取第 1 項：`yield` 算 1 次、先建 `List<int>` 算 4 次）、比較 2（完整走訪兩次：直接重跑 `yield` 算 8 次、先 `ToList()` 再走訪兩次算 4 次且計算全在 `ToList()` 當下完成）與比較 3（`ToList()` 保存整數後 `mutableSource.Add(4)`，走訪 `snapshot` 仍為 10、20、30，累計計算 3 次）。 |
| 不誤當快取與成本前提 | 教材、速查頁與判準明確說明 `IEnumerable<T>` 不是結果快取，不宣稱 `yield` 零配置或必定更快，不製作效能基準專案、不以微小計時數字下普遍結論。 |
| 保存元素與深拷貝邊界 | 主範例以單純整數（值型別 `int`）解釋結果保存，並於教材、速查頁與判準明確區分「保存輸出元素」與「深層複製來源物件」，指出元素為參考型別時 `List<T>` 只複製指向原物件的參考，不作為通用深拷貝保證。 |
| 題目、解答與判準 | 解釋題四點判準、HTML 預測題 `AddOne` 實測輸出 `A=0 B=3 S2 S3 S4 C=3`、修改題參考解與 `08-answer` 輸出（總和 60、第 2 次使用維持 10、20、30、累計計算 3 次）皆與教材敘述一致；沿用 2026-12-05 Node.js 19 個互動邏輯情境驗證與三個 `<details>` 預設收合檢查。 |
| 來源與版本 | [RESOURCES](../course/08-yield-or-list/RESOURCES.md) 列有 Microsoft Learn Iterators（`#choose-an-iterator-or-collection`）、`Enumerable.ToList<TSource>`、`List<T>(IEnumerable<T>)` 建構函式、CA1851 與 C# 規格 `15.16.6.1` 來源、適用版本（`net10.0` 實測）及 2026-12-05 驗證日期。 |
| 組織與連結 | 程式沿用共用專案 `YieldTutorial`，主線沿用同一篇筆記。沿用 2026-12-05 製作檢查之 9 份新增／修改文件本機連結（含 CSS／JS 引用）與 35 個錨點目標。主線筆記開頭已更新為第八單元完成驗收。 |
| 索引與歸檔邊界 | 根目錄 `README.md` 未列入暫存課程；原始課堂筆記未變動；正式歸檔仍由 [Ticket 10](10-publish-course.md) 處理。 |

限制：真實瀏覽器渲染互動測試與視覺排版檢查（含 1024px／480px 視窗水平溢出與列印版面），以及外部 Microsoft Learn 錨點 `id` 的直接網頁抓取查驗均未執行。本次驗收重測以 `--no-restore`／`--no-build` 執行，沿用專案既有還原結果。原始課堂筆記保持原文；本紀錄不保存學生作答、能力或個人學習進度。
