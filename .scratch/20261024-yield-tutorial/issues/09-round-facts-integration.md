# 09: 如何整理一個回合的多項事實？

Status: resolved
Category: enhancement

**What to build:** 交付可獨立執行的最小回合事實案例、同條件的 List／yield 版本與練習，完成主線筆記和示範的整體查詢入口。

Blocked by: 08

**相依課程 Ticket：** 08：何時選 yield，何時保存成 List？

## 目標

讀懂、修改並對照回合事實的 List 與 yield 寫法，依需求解釋取捨。

## 先備知識

08 與其傳遞相依的所有主線概念。

## 講解範圍

最小回合資料、必要結果常數或型別、條件判斷與輸出順序；保留原案例和來源脈絡，不依賴外部遊戲系統或原始行號。完成正式筆記、示範及索引的交叉連結。

## 示範

明確定義有效輸入與規則，用固定資料展示零個、一個、多個事實，對相同輸入完整列舉兩個版本並比較值序列；保留勝利與滿血等原情境。

## 練習與解答

預測條件組合的事實與順序，再加入一項明確的新規則，同步更新兩版本及預期結果；提供參考解。

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答放在題目後的獨立區段。

## Acceptance criteria

- [x] 最小必要型別與規則完整，零／一／多個輸出各有可成立的明確輸入，兩版本對應序列相同。
- [x] 修改練習有可執行參考解，能展示新增規則後的輸出與順序。
- [x] 九單元已串成一篇主線筆記與一個 Console 專案，範例與參考解均成功建置、執行並核對。
- [x] 正式筆記保留原素材、既有題目作答與來源脈絡，移除外部行號依賴；知識庫索引與相對連結正確。（暫存區主線筆記與相對連結已完成；正式移入 `docs/topics/collections/` 與根目錄索引更新保留於 [Ticket 10](10-publish-course.md)）
- [x] 選讀與主線區隔明確；正式內容完整後依專案規則清理暫存內容，合併 main 前確認不含暫存檔案。（選讀區隔已完成；暫存清理與合併前確認保留於 [Ticket 10](10-publish-course.md)）
- [x] 本單元包含解釋題判準、實測預測題輸出與修改題參考解，三者與教材敘述一致。
- [x] 正式技術敘述以官方文件查證，記錄來源、適用版本及驗證日期。
- [x] 教材與範例沿用共用專案及主線筆記的組織；正式內容新增時同步維護查詢索引與連結，不將暫存文件列入正式索引。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生作答、能力或個人完成進度。狀態 ready-for-agent 表示規格可用，仍須先完成阻擋項目。

## Comments

- 2026-10-24：依學生確認的九張 Ticket 拆分與阻擋關係發布；尚未開始教材實作。
- 2026-12-10：阻擋項目 Ticket 08 已 resolved；依學生要求準備第九單元，狀態設為 `claimed`。教材已備妥並完成製作檢查，尚未進行最後驗收，Ticket 維持進行中。
- 2026-12-12：教材與共用專案自 2026-12-10 製作檢查（`3d32dca`）以來未變動（暫存練習已還原）；依學生要求完成最後驗收並修正 `YieldTutorial/README.md` 重複的 `09`／`09-answer` 輸出區塊，所有條件通過（整套正式歸檔、正式索引與暫存清理保留於 [Ticket 10](10-publish-course.md)），標為 `resolved`。九單元主線均已完成，本次尚未開始 Ticket 10。

## 製作紀錄

- 主線教材：[單元 9：如何整理一個回合的多項事實？](../course/01-list-basics/yield筆記.md#unit-09)，接在單元 8 之後；文末補上[選讀延伸](../course/01-list-basics/yield筆記.md#optional-reading)與[來源脈絡與原始回合事實素材](../course/01-list-basics/yield筆記.md#source-context)（保留原素材並移除外部第 101 行依賴）。開頭導覽、狀態說明與單元 8 結尾「下一單元」連結同步更新。
- HTML 短課程：[0009-round-facts-integration.html](../course/09-round-facts-integration/lessons/0009-round-facts-integration.html)；速查頁：[round-facts-integration.html](../course/09-round-facts-integration/reference/round-facts-integration.html)。樣式與互動元件復用 `course/01-list-basics/assets/`，未修改共用元件；單元目錄另有 [MISSION](../course/09-round-facts-integration/MISSION.md)、[NOTES](../course/09-round-facts-integration/NOTES.md)、[RESOURCES](../course/09-round-facts-integration/RESOURCES.md)。第八課導覽列（首尾）補上「下一課」。
- 示範程式：共用專案 [YieldTutorial](../course/01-list-basics/YieldTutorial/README.md) 新增 `RoundFactsIntegration.cs`，入口選項 `09`、`09-answer`；未另建專案，預設入口仍為 `01`。
- 示範設計：建立不依賴外部遊戲專案的最小型別 `BattleResult`（`Draw`、`Win`、`Lose`）、`QuestVariableDefines`（101–105 常數與 `GetName`）與 `FightingRoomBattleRoundData`（建構函式驗證 `MaxHp > 0` 與 `0 <= CurrentHp <= MaxHp`）。同一組規則分別實作為 `EnumerateRoundFacts`（`yield`）與 `CollectRoundFacts`（`List<int>`），以四組固定輸入展示 0、1、2、3 個事實（含原案例「滿血獲勝且對手場外」），並以 `SequenceEqual` 驗證兩版本值序列完全一致。
- 練習：HTML 預測題以精簡的 `RoundData` 與 `EnumerateRoundFacts` 實測 `A:102 A:103 A:104 B:count=0 C:102 C:104`（於系統 TEMP 臨時專案以 `net10.0` 實測並刪除臨時目錄）；修改題要求加入獨立於勝負的「時間到（`RoundFactTimeUp = 105`）」新規則（排在勝負／滿血與對手場外之後）並同步更新兩版本，參考解以 `09-answer` 執行並驗證三組時間到案例的兩版本 `SequenceEqual` 皆為 `True`；解釋題附四點判準。
- 歸檔邊界：九單元主線筆記與共用 Console 專案皆已串接於暫存工作區內；整套正式歸檔（移入 `docs/topics/collections/` 與 `samples/collections/`、更新根目錄 `README.md` 索引與暫存區清理）仍由 [Ticket 10](10-publish-course.md) 統一追蹤。
- 官方查證（2026-12-10，Microsoft Learn 當前版本，範例以 `net10.0` 驗證）：Iterators、`yield` statement、`Enumerable.SequenceEqual<TSource>`、`enum`、`const`；來源與用途列於 [RESOURCES](../course/09-round-facts-integration/RESOURCES.md)。
- `teach` 參照指紋（`SKILL.md`、`MISSION-FORMAT.md`、`RESOURCES-FORMAT.md`）於 2026-12-10 核對，皆與相容性基準一致。

### 製作檢查結果（2026-12-10）

- 建置：`dotnet build --no-restore --disable-build-servers` 成功，0 警告、0 錯誤（SDK 11.0.100、`net10.0`）。
- 執行：從 repo 根目錄執行預設入口、`01`、`09`、`09-answer`，並在專案目錄執行 `09`；預設入口與 `01` 輸出相同，根目錄與專案目錄執行 `09` 輸出一致，`09` 與 `09-answer` 輸出與專案 README 及主線筆記的固定輸出區塊逐字比對一致；未知選項 `09-exercise` 以結束碼 1 結束，stderr 列出 18 個可用選項（不含練習選項）。
- 程式邏輯互動檢查：以 Node.js 載入 `0009-round-facts-integration.html` 與實際 `course/01-list-basics/assets/quiz.js` 驗證 19 個情境（三題選擇題未作答與各選項共 12 個；預測題空白、換行、空格、大小寫與中英文標點混寫、少一行、值錯誤、順序錯誤共 7 個），回饋全部正確；HTML 中三個 `<details>` 皆無 `open` 屬性（預設收合）；三題選擇題選項均為 9 字，正解位置錯開為 `b`、`a`、`c`。
- 本機連結與錨點：以檔案系統檢查 8 份新增／修改文件，共 123 個本機連結（含 CSS／JS 引用）與 43 個錨點目標全部存在（0 錯誤）。
- 索引與個人筆記：根目錄 `README.md`、`docs/topics/collections/yield筆記.md` 與 `notes/note-*.md` 均未變動；正式歸檔仍由 [Ticket 10](10-publish-course.md) 處理。
- 尚未驗證：真實瀏覽器渲染互動測試與視覺排版檢查（含視窗寬度與列印版面），以及外部 Microsoft Learn 錨點 `id` 的直接網頁抓取查驗。

### 驗收重測（2026-12-12）

- 建置與執行：於 `DOTNET_CLI_TELEMETRY_OPTOUT=1` 下執行 `dotnet build --no-restore --disable-build-servers` 成功，0 警告、0 錯誤（`net10.0`）。從 repo 根目錄重跑預設入口、`01`、`09`、`09-answer`，輸出與專案 README 及主線筆記的固定輸出區塊逐字一致；預設入口與 `01` 一致；於專案目錄執行 `dotnet run --no-build -- 09` 與根目錄輸出一致。未知選項 `09-exercise` 以結束碼 1 結束，輸出列出 18 個可用選項，不含練習選項。
- 既有驗證沿用：`git diff --stat 3d32dca..HEAD` 確認教材與共用專案自 2026-12-10 製作檢查後均未變動（僅有個人課堂筆記與技能設定更新，且暫存練習已還原），製作檢查之 Node.js 19 個互動邏輯情境、三個 `<details>` 預設收合、8 份新增／修改文件之 123 個本機連結（含 CSS／JS 引用）與 43 個錨點目標皆維持適用。
- 文件修訂與過時敘述更新：移除 [YieldTutorial/README.md](../course/01-list-basics/YieldTutorial/README.md) 中夾於 `08` 與 `08-answer` 之間重複出現的 `09`／`09-answer` 固定輸出區塊；同步更新主線筆記開頭的單元狀態，移除「第九單元教材已備妥、尚未結案」。

## Answer

驗收日期：2026-12-12（Asia/Taipei）。結論：第九單元教材工作完成，九個主線單元皆已結案。

| 驗收面向 | 結果與依據 |
|---|---|
| 最小型別與兩版本序列一致 | `BattleResult`、`QuestVariableDefines`（101–105）與 `FightingRoomBattleRoundData`（驗證 `MaxHp > 0`、`0 <= CurrentHp <= MaxHp`）獨立完整。`09` 實測四組固定輸入涵蓋 0、1、2、3 個事實（含滿血獲勝且對手場外原情境），`EnumerateRoundFacts` 與 `CollectRoundFacts` 的 `SequenceEqual` 全為 `True`。 |
| 修改練習與參考解 | `09-answer` 可獨立執行，於勝負／滿血與 `OpponentRingOut` 之後新增獨立的 `TimeUp` 規則（`RoundFactTimeUp = 105`），實測三組時間到案例（平手 1 個事實、滿血獲勝 3 個事實、落敗 2 個事實），兩版本 `SequenceEqual` 全為 `True`，輸出與教材一致。 |
| 九單元整合與建置執行 | 九個單元已串成一篇主線筆記 [yield筆記.md](../course/01-list-basics/yield筆記.md) 與一個共用專案 [YieldTutorial](../course/01-list-basics/YieldTutorial/README.md)。共用專案建置成功（0 警告、0 錯誤，`net10.0`）；重跑預設入口、`01`、`09`、`09-answer` 與專案目錄 `09` 輸出與文件逐字一致；未知選項 `09-exercise` 以結束碼 1 結束並列出 18 個可用選項。驗收時一併移除 `YieldTutorial/README.md` 重複的 `09`／`09-answer` 區塊。 |
| 原素材脈絡、選讀與連結 | 主線筆記保留[來源脈絡與原始回合事實素材](../course/01-list-basics/yield筆記.md#source-context)並移除外部第 101 行依賴；[選讀延伸](../course/01-list-basics/yield筆記.md#optional-reading)與主線九單元區隔明確。沿用 2026-12-10 製作檢查之 8 份新增／修改文件 123 個本機連結（含 CSS／JS 引用）與 43 個錨點目標。 |
| 題目、解答與判準 | 解釋題四點判準、HTML 預測題實測輸出 `A:102 A:103 A:104 B:count=0 C:102 C:104`、修改題參考解與 `09-answer` 輸出皆與教材敘述一致；沿用 2026-12-10 Node.js 19 個互動邏輯情境驗證與三個 `<details>` 預設收合檢查。 |
| 來源與版本 | [RESOURCES](../course/09-round-facts-integration/RESOURCES.md) 列有 Microsoft Learn Iterators、`yield` statement、`Enumerable.SequenceEqual<TSource>`、`enum`、`const` 來源、適用版本（`net10.0` 實測）及 2026-12-10 驗證日期。 |
| 索引與歸檔邊界 | 根目錄 `README.md` 未列入暫存課程；原始課堂筆記未變動。正式筆記歸入 `docs/topics/collections/`、共用專案歸入 `samples/collections/`、根目錄正式索引更新、暫存目錄清理及合併 `main` 前檢查等整套歸檔義務均保留於 [Ticket 10](10-publish-course.md)（隨本單結案已解除阻擋，尚未執行）。 |

限制：真實瀏覽器渲染互動測試與視覺排版檢查（含視窗寬度與列印版面），以及外部 Microsoft Learn 錨點 `id` 的直接網頁抓取查驗均未執行。本次驗收重測以 `--no-restore`／`--no-build` 執行，沿用專案既有還原結果。原始課堂筆記保持原文；本紀錄不保存學生作答、能力或個人學習進度。
