# 07: 為什麼再次列舉可能得到不同結果？

Status: resolved
Category: enhancement

**What to build:** 讓讀者在可重複列舉的 yield 範例中執行兩次列舉，觀察計算次數，並比較兩次列舉之間改變輸入的結果。

Blocked by: 05

**相依課程 Ticket：** 05：迭代器方法何時真正執行？

## 目標

辨認重複列舉中的重新計算、副作用與可變輸入。

## 先備知識

05 的延遲執行與迭代器主體執行時機。

## 講解範圍

同一 IEnumerable 的重新列舉、可觀察副作用與可變輸入；與同一列舉器繼續取值、列舉期間修改 List 的情境區分。

## 示範

用明確計數或事件標記記錄每次迭代器主體執行，再於兩次完整列舉之間修改輸入；不讓主範例在走訪 List 期間新增元素。

## 練習與解答

預測兩次輸出與計算次數，修改列舉間的輸入；解釋為何再次取得列舉器不等於沿用上次的進度。

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答放在題目後的獨立區段。

## Acceptance criteria

- [x] 固定輸入、變動輸入與重複計算均有可重現結果及原因說明。
- [x] 不把範例行為泛化為所有 IEnumerable 都保證可重複列舉或回傳相同結果。
- [x] 將列舉期間修改集合的限制獨立說明，未以該情境混充重新列舉的結果變動。
- [x] 本單元包含解釋題判準、實測預測題輸出與修改題參考解，三者與教材敘述一致。
- [x] 正式技術敘述以官方文件查證，記錄來源、適用版本及驗證日期。
- [x] 教材與範例沿用共用專案及主線筆記的組織；正式內容新增時同步維護查詢索引與連結，不將暫存文件列入正式索引。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生作答、能力或個人完成進度。狀態 ready-for-agent 表示規格可用，仍須先完成阻擋項目。

## Comments

- 2026-10-24：依學生確認的九張 Ticket 拆分與阻擋關係發布；尚未開始教材實作。
- 2026-12-03：阻擋項目 Ticket 05 已 resolved；依學生要求準備第七單元，狀態設為 `claimed`。教材已備妥並完成製作檢查，尚未進行最後驗收，Ticket 維持進行中。
- 2026-12-05：教材與共用專案自 2026-12-03 製作檢查（`4b4cbdd`）以來未變動；依學生要求完成最後驗收，所有條件通過，標為 `resolved`。本次不開始 Ticket 08、不執行正式歸檔。

## 製作紀錄

- 主線教材：[單元 7：為什麼再次列舉可能得到不同結果？](../course/01-list-basics/yield筆記.md#unit-07)，接在單元 6 之後、原有回合事實筆記之前；單元 6 結尾補上往單元 7 的連結，開頭導覽與狀態說明同步更新。
- HTML 短課程：[0007-repeated-enumeration.html](../course/07-repeated-enumeration/lessons/0007-repeated-enumeration.html)；速查頁：[repeated-enumeration.html](../course/07-repeated-enumeration/reference/repeated-enumeration.html)。樣式與互動元件復用 `course/01-list-basics/assets/`，未修改共用元件；單元目錄另有 [MISSION](../course/07-repeated-enumeration/MISSION.md)、[NOTES](../course/07-repeated-enumeration/NOTES.md)、[RESOURCES](../course/07-repeated-enumeration/RESOURCES.md)。第六課導覽列（首尾）補上「下一課」。
- 示範程式：共用專案 [YieldTutorial](../course/01-list-basics/YieldTutorial/README.md) 新增 `RepeatedEnumeration.cs`，入口選項 `07`、`07-answer`；未另建專案，預設入口仍為 `01`。
- 示範設計：產生端 `Squares(List<int> source)` 以靜態欄位 `computeCount` 作為明確計數，並在每次進入主體時印出「開始一次新的走訪」。情境 1 為固定輸入列舉兩次（值相同、計算 6 次）；情境 2 在兩次完整列舉之間 `numbers.Add(4)`（第二次多出 `16`、計算 7 次）；情境 3 對同一序列取得兩個列舉器，`second` 從 `1` 開始、`first` 接著給出 `9`。列舉期間 `source.Add(99)` 只放在最後的獨立對照，擲出 `InvalidOperationException`；主範例沒有在走訪 List 期間新增元素。
- 練習：HTML 預測題以較短的 `Doubles` 預測兩次輸出與計算次數，於系統 TEMP 臨時專案實測輸出 `calls=0 A2 A4 B2 B4 B6 calls=5`，臨時專案已刪除。修改題在列舉之間修改輸入：練習 A 對同一個 List `Remove(2)`、`Add(5)`，練習 B 讓區域變數改指向新 List，參考解以 `07-answer` 執行（第 2、3 次都得到 `1 9 25`，累計計算 9 次）。解釋題附四點判準，涵蓋「再次取得列舉器不沿用進度」。
- 不泛化：教材與判準限定於同步 yield 迭代器與 `List<T>`；說明 `IEnumerable<T>` 只約定能取得列舉器，`IEnumerator<T>` 通用說明對列舉期間修改為「行為未定義」，`List<T>` 擲出例外是它自己文件記載的行為。
- 官方查證（2026-12-03，Microsoft Learn 當前版本，範例以 `net10.0` 驗證）：Iterators（`#understand-deferred-element-production`、`#choose-an-iterator-or-collection`）、C# 規格 `15.16.5.1`、`15.16.5.2`、`15.16.6.1`、`15.16.6.2`、`List<T>.GetEnumerator` 備註、`IEnumerator<T>` 備註、CA1851；來源與用途列於 RESOURCES。
- `teach` 參照指紋（`SKILL.md`、`MISSION-FORMAT.md`、`RESOURCES-FORMAT.md`）於 2026-12-03 核對，皆與相容性基準一致。

### 製作檢查結果（2026-12-03）

- 建置：`dotnet build` 成功，0 警告、0 錯誤（SDK 11.0.100、`net10.0`、Runtime 10.0.15）。
- 執行：從 repo 根目錄執行 `01`～`07` 與各自的 `-answer` 共 14 個選項，輸出與專案 README 的固定輸出區塊以程式逐字比對一致；預設入口輸出與 `01` 相同；在專案目錄執行 `dotnet run -- 07` 與根目錄輸出一致；未知選項 `07-exercise` 列出 14 個可用選項並以結束碼 1 結束。
- 程式碼與輸出一致性：主線筆記單元 7 與 HTML 課程頁中的 `Squares`、`PrintAll`、`Advance`、情境 1～3 與對照段、`RunExerciseAnswer`，均與 `RepeatedEnumeration.cs` 比對一致（忽略縮排；主線筆記把三個輔助方法依閱讀順序排列）。主線筆記的 `07`／`07-answer` 輸出區塊與 HTML 輸出節錄皆包含於實際輸出；`Doubles` 預測題來自臨時專案實測，不在共用專案中。
- 瀏覽器互動：透過本機 HTTP 伺服器與 Microsoft Edge Headless（Chrome DevTools Protocol），在真實瀏覽器 DOM 點擊驗證 22 個情境：三題選擇題的未作答與各選項（12 個），預測題的空白、換行、單行空格、大小寫混寫、中英文標點混寫，以及少一行、誤以為快取、首行錯誤、多填、順序錯誤（10 個），回饋全部正確。`course.css`、`quiz.js` 正常載入；三個 `<details>` 預設收合；選擇題選項字元數為 8／8／6，正解位置 `b`、`a`、`c`。
- 視覺：課程頁與速查頁在 1024px 與 480px 寬度下檢視分段截圖，頁面本身沒有水平溢出（`scrollWidth <= innerWidth`）；長程式碼行在程式碼區塊內部橫向捲動。
- 連結：課程頁 10 個本機連結與 2 個 CSS／JS 引用、速查頁 4 個本機連結皆回應 200，HTML 錨點存在；Markdown 文件的本機連結與錨點另以檔案系統檢查（見下一項）；第六課兩個「下一課」連結回應 200。外部 Microsoft Learn 錨點 `understand-deferred-element-production`、`choose-an-iterator-or-collection`、`151651-general`、`151652-advance-the-enumerator`、`151661-general`、`151662-the-getenumerator-or-getasyncenumerator-method` 與 `IEnumerator<T>` 頁的 `remarks` 皆存在；`List<T>.GetEnumerator` 頁的 Remarks 標題沒有 `id`，本單元改連頁面本身。
- 檔案系統檢查：包含本 Ticket 在內的 9 份新增／修改文件，共 100 個本機連結（含 CSS／JS 引用）、32 個錨點目標全部存在。
- 索引與個人筆記：根目錄 `README.md` 未加入暫存課程；`notes/note-*.md` 未變動；正式歸檔仍由 [Ticket 10](10-publish-course.md) 處理。
- 尚未驗證：列印版面。
- 發現的跨單元問題（未在本次修改）：C# 規格頁迭代器章節已改為 15.16.x，第五、六單元教材與 RESOURCES 使用的 `#15155-enumerator-objects`、`#151552-advance-the-enumerator`、`#151554-dispose-of-resources`、`#15156-enumerable-objects` 已不存在；第二單元等處 `List<T>.GetEnumerator` 的 `#remarks` 錨點也無對應 `id`。

### 驗收重測（2026-12-05）

- 建置與執行：`dotnet build --no-restore` 成功，0 警告、0 錯誤（SDK 11.0.100、`net10.0`）。從 repo 根目錄重跑預設入口、`01`、`07`、`07-answer`，輸出與專案 README 對應的固定輸出區塊逐字一致；預設入口與 `01` 一致；於專案目錄執行 `dotnet run --no-build -- 07` 與根目錄輸出一致。未知選項 `07-exercise` 以結束碼 1 結束，輸出列出 14 個可用選項，不含練習選項。
- 既有驗證沿用：`git diff --stat 4b4cbdd..HEAD` 確認教材與共用專案自 2026-12-03 製作檢查後均未變動（僅有個人課堂筆記更新），製作檢查之程式碼比對、瀏覽器 22 個互動情境、1024px／480px 視覺檢視、100 個本機連結、32 個錨點與 Microsoft Learn 外部錨點皆維持適用。
- 過時敘述更新：同步更新主線筆記開頭的單元狀態，移除「第七單元教材已備妥、尚未結案」。

## Answer

驗收日期：2026-12-05（Asia/Taipei）。結論：第七單元教材工作完成。

| 驗收面向 | 結果與依據 |
|---|---|
| 建置與重複列舉實測 | 共用專案建置成功，0 警告、0 錯誤（SDK 11.0.100、`net10.0`）。重跑預設入口、`01`、`07`、`07-answer` 與專案目錄 `07`，輸出與專案 README 固定輸出逐字一致；未知選項 `07-exercise` 以結束碼 1 結束並列出 14 個可用選項。`07` 完整展示情境 1（固定輸入列舉兩次、計算 6 次）、情境 2（兩次列舉之間 `numbers.Add(4)`、第 2 次多出 `16`、計算 7 次）、情境 3（`first` 與 `second` 兩個列舉器進度獨立），以及獨立對照段（列舉期間 `source.Add(99)` 擲出 `InvalidOperationException`）。 |
| 不泛化邊界 | 教材與判準限定於同步 yield 迭代器與 `List<T>`，明確說明 `IEnumerable<T>` 只約定能取得列舉器，不保證可重複列舉、每次結果相同、成本低或無副作用；並區分 `IEnumerator<T>` 通用說明的「行為未定義」與 `List<T>` 文件記載的例外行為。 |
| 列舉期間修改獨立對照 | 主範例不在走訪 List 期間修改集合；列舉期間 `source.Add(99)` 獨立為最後對照段，明確說明其為列舉器失效引發的 `InvalidOperationException` 錯誤，未混充為重新列舉的結果變動。 |
| 題目、解答與判準 | 解釋題四點判準（涵蓋再次取得列舉器不沿用進度）、HTML 預測題 `Doubles` 實測輸出 `calls=0 A2 A4 B2 B4 B6 calls=5`、修改題參考解與 `07-answer` 輸出皆與教材敘述一致；沿用 2026-12-03 瀏覽器 DOM 22 個互動情境驗證結果。 |
| 來源與版本 | [RESOURCES](../course/07-repeated-enumeration/RESOURCES.md) 列有 Microsoft Learn、C# 規格 15.16.x、`List<T>.GetEnumerator`、`IEnumerator<T>` 與 CA1851 來源、適用版本（`net10.0` 實測）及 2026-12-03 驗證日期，外部錨點均已查驗存在。 |
| 組織、視覺與連結 | 程式沿用共用專案 `YieldTutorial`，主線沿用同一篇筆記。沿用 2026-12-03 製作檢查之 100 個本機連結、32 個錨點與 1024px／480px 視窗分段檢視（無水平溢出、三個解答區預設收合）。主線筆記開頭已更新為第七單元完成驗收。 |
| 索引與歸檔邊界 | 根目錄 `README.md` 未列入暫存課程；原始課堂筆記未變動；正式歸檔仍由 [Ticket 10](10-publish-course.md) 處理。 |

限制：列印版面未驗證。CLI 初始化目錄使用系統 TEMP 下的 `CsharpWorkshop-dotnet-cli`（本次驗收重測以 `--no-restore`／`--no-build` 執行，沿用專案既有還原結果）。原始課堂筆記保持原文；本紀錄不保存學生作答、能力或個人學習進度。
