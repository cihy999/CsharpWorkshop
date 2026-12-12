# 10: 整套課程如何歸入正式知識庫？

Status: resolved
Category: enhancement

**What to build:** 九個課程單元完成後，整合正式主線筆記與共用示範專案，依根目錄 README 的分類規則歸檔，更新查詢索引並清理暫存工作區。

Blocked by: 01, 02, 03, 04, 05, 06, 07, 08, 09

## 範圍

這是課程整理工作，不是第十堂課。各單元可在暫存工作區完成並結案；本 Ticket 不作為各單元的結案前提。

### 第一單元的補充知識

除主線教材外，以下課堂延伸話題也納入正式歸檔。素材見 [第一單元課堂筆記](../notes/note-01-list-basics.md)，歸檔時整理成概念說明與範例，不以個人作答或學習進度形式收錄。

- 走訪的含義、讀取與移除的差異，以及 `for`／`foreach` 在索引需求與走訪規則上的選擇。
- `List<int>` 的記憶體關係：變數參考 List 物件，List 管理內部 `int[]`，整數值存放於陣列中。
- `Count` 與 `Capacity`、容量不足時配置較大陣列並複製元素，以及舊陣列成為可回收垃圾的條件。
- 已知元素數量時使用 `new List<int>(100)` 預留容量，與預先放入 100 個 0 的差異；說明預留容量不保證位址固定。

走訪說明可併入 List 基礎正文；記憶體配置整理為補充閱讀，保留主線由淺入深的順序。具體檔名於正式整理時依主要主題決定。

### 既有正式筆記的修正

- [列舉器與集合](../../../docs/topics/collections/C%23筆記%20-%20列舉器與集合.md) 寫「如果是開頭列舉器，會拿到 null」。官方只說 Current 在此時未定義；2026-11-07 以 .NET 10 實測，該筆記的陣列非泛型列舉器擲出 `InvalidOperationException`（見 [單元 3](../course/01-list-basics/yield筆記.md#unit-03)）。歸檔時改寫為「未定義、不可依賴」，並連到單元 3。

## Acceptance criteria

- [x] 整合九個單元的主線筆記，保留原案例、既有題目作答與來源脈絡，移除外部行號依賴。（依學生指示改以快速查詢與回憶導向，拆為 4 篇主題知識文章，移除課程互動練習，原課程教材與個人筆記保留於非 `main` 分支的 `.scratch/`）
- [x] 上述「走訪」與 `List<int>` 記憶體配置延伸知識均已整理至正式筆記，提供可查詢入口、相關範例與官方來源；不直接以個人課堂問答作為正式文章。
- [x] 記憶體相關敘述區分 API 行為與 .NET 版本的實作細節；查證容量擴充規則、複製與 GC 說明，以 `tags`（`.NET10`）與內文實作段註記版本，修改時間由 Git 歷史記錄。
- [x] 正式筆記歸入 `docs/topics/collections/`，共用 Console 示範專案歸入 `samples/collections/`；不升級其他既有專案。
- [x] 根目錄 README 的主題索引與關鍵字入口連到正式筆記及範例；暫存文件不列入正式索引。
- [x] 歸檔後修正教材、速查頁、共用資源及專案的相對連結與執行指令；確認沒有對 `.scratch/` 的必要依賴。
- [x] 正式共用專案可建置，各單元與參考解的實際輸出符合教材。
- [x] 確認正式內容完整；依學生指示，本 feature 的互動課程與 `notes/note-*.md` 保留於非 `main` 分支的 `.scratch/20261024-yield-tutorial/` 供日後重新上課與複習，不執行暫存刪除。合併 `main` 前仍須確認合併結果不包含 `.scratch/` 檔案。

## Notes

`ready-for-agent` 表示工作規格已列出，仍須等待所有阻擋 Ticket 完成。只追蹤教材整理狀態，不記錄學生學習進度。

## Answer

結案日期：2026-12-12（Asia/Taipei）。

- **正式知識文章**（均含 HackMD／GitHub 通用 YAML Front Matter、`#` 一級標題、`.NET10` 標籤，且移除筆記互連）：
  - `docs/topics/collections/List 基礎與走訪.md`
  - `docs/topics/collections/List 記憶體配置與容量擴充.md`
  - `docs/topics/collections/IEnumerable 與列舉器協定.md`
  - `docs/topics/collections/yield 運作與生命週期.md`
  - `docs/topics/collections/yield 與 List 取捨與回合事實案例.md`
  - 既有 `docs/topics/collections/列舉器與集合.md`（已修正開頭 `Current` 為未定義、不可依賴，並移除筆記互連）
- **共用示範專案**：`samples/collections/YieldTutorial/`（維持 `net10.0`），建置 0 警告 0 錯誤，預設入口與 `01`～`09`、`01-answer`～`09-answer` 共 19 組輸出均已實測驗證與 README 逐字一致。
- **知識庫索引與自動檢查**：根目錄 `README.md` 已更新主題索引、關鍵字入口與文件規範；新增 `scripts/check-kb.ps1` 與 `.github/workflows/check-kb.yml`，實測檢查 22 篇主題文章、71 個本機連結、0 處 `.scratch/` 依賴與專案建置全數通過。
- **暫存工作區處理**：依學生決定，互動課程（HTML 短課程、速查頁、練習題）與個人課堂筆記保留於非 `main` 分支的 `.scratch/20261024-yield-tutorial/` 供日後重新上課；合併 `main` 時仍須排除 `.scratch/`。

## Comments

- 2026-10-24：作為 Ticket 01 驗收條件調整版的一部分提出，集中追蹤整套課程的正式歸檔；目前尚未開始執行。
- 2026-10-24：依學生要求，明確納入「走訪」、for／foreach 選擇與 List<int> 記憶體配置的延伸知識。原始課堂筆記維持原文；正式歸檔時另行整理與查證，不因筆記形式不正式而排除知識內容。
- 2026-10-24：依學生指定的個人筆記編輯權，歸檔與清理均排除 `notes/note-*.md`；知識內容另行整理，原始筆記僅由學生操作。
- 2026-12-12：已認領並完成正式歸檔與檢查（Ticket 維持 `claimed`，待學生確認正式內容完整後再執行暫存工作區清理與結案）：
  - 主線筆記整合歸入 `docs/topics/collections/yield筆記.md`（保留原回合事實素材與來源脈絡、移除外部行號依賴，並於單元 1 正文併入「走訪（Traverse）」定義與 `for`／`foreach` 選擇說明）。
  - 第一單元 `List<int>` 記憶體配置延伸知識已依 Microsoft Learn 與 `.NET 10` (`dotnet/runtime v10.0.0`) 原始碼查證（2026-12-12），整理為獨立補充文章 `docs/topics/collections/List 記憶體配置與容量擴充.md`，明確區分公開 API 契約與 .NET 10 實作細節。
  - 九個單元的 HTML 短課程、速查頁與共用資源（`course.css`、`quiz.js`）歸入 `docs/topics/collections/yield-tutorial/`，並移除草稿字樣與修正全部相對路徑。
  - 既有正式筆記 `docs/topics/collections/C#筆記 - 列舉器與集合.md` 已修正 `Current` 開頭取值說明為「未定義、不可依賴」並連到 `yield筆記.md#unit-03`。
  - 共用 Console 專案歸入 `samples/collections/YieldTutorial/`（維持 `net10.0`，未改動其他既有專案）；實測建置 0 警告 0 錯誤，預設入口與 `01`～`09`、`01-answer`～`09-answer` 共 19 組輸出均與 `samples/collections/YieldTutorial/README.md` 逐字一致。
  - 根目錄 `README.md` 的「主題索引」與「關鍵字入口」已更新指向正式文章與範例，未列入任何暫存檔案。
  - 靜態連結與依賴稽核：共檢查 258 個本機連結與錨點，0 個失效連結，正式檔案對 `.scratch/` 依賴為 0。
  - 待辦（AC #8）：待學生檢視並確認正式內容完整後，清理 `.scratch/20261024-yield-tutorial/`（移除 `course/`、`issues/`、`spec.md`、`map.md`，完整保留 `notes/note-*.md` 及其父目錄）；未執行 `git commit` 或 `git push`。
- 2026-12-12（範圍調整）：依學生指示調整歸檔形式：
  - 互動課程（HTML 短課程、速查頁、預測與練習教材）與個人課堂筆記留在非 `main` 分支的 `.scratch/20261024-yield-tutorial/` 供日後重溫上課，不再清理該目錄；合併 `main` 時仍須排除 `.scratch/`。
  - `docs/topics/collections/` 改為快速查詢與回憶導向的精簡知識文章，拆為 4 篇（`List 基礎與走訪.md`、`IEnumerable 與列舉器協定.md`、`yield 運作與生命週期.md`、`yield 與 List 取捨與回合事實案例.md`）加補充篇（`List 記憶體配置與容量擴充.md`），全數加上 YAML Front Matter（`title`、`tags`）與 `#` H1，且移除筆記互連，統一由根目錄 `README.md` 索引導覽。
  - 已同步建立 `scripts/check-kb.ps1` 與 `.github/workflows/check-kb.yml` 自動驗證格式、連結與範例建置。
