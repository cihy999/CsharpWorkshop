# 07: 整套課程如何歸入正式知識庫？

Status: ready-for-agent
Category: enhancement

**What to build:** 六個課程單元全數結案後，依 `docs/agents/kb-rules.md` 從課程內容提煉精簡速查知識文章歸入 `docs/topics/concurrency/`，將共用示範專案歸入 `samples/concurrency/ConcurrencyBasicsTutorial/`，更新根目錄 `README.md` 索引並通過 `scripts/check-kb.ps1` 檢查。

Blocked by: 01, 02, 03, 04, 05, 06

**相依課程 Ticket：** [01](01-captured-variables.md)、[02](02-concurrency-models-and-context-switching.md)、[03](03-race-condition-and-critical-section.md)、[04](04-lock-and-antipatterns.md)、[05](05-monitor-and-dotnet-lock.md)、[06](06-deadlock-and-integration.md)

## 範圍

這是課程整理與正式歸檔工作，不是第七堂課。各單元可在暫存工作區內完成並結案；本 Ticket 不阻擋單元 01–06 結案。

- 依快速查詢與回憶導向，將六個單元提煉為適當拆分的正式知識文章（例如：閉包與捕獲變數、並行模型與競態條件、`lock`／`Monitor` 與 `.NET 10` `Lock`、鎖定安全與 Deadlock 防範；實際拆分與檔名於歸檔時確認）。
- 正式文章不收錄互動課程、預測題或練習流程，開頭固定含 YAML Front Matter（`title`、`tags`，標註 `.NET10`）與 `#` 一級標題，且 `docs/topics/` 下文章彼此不互連。
- 若課堂進行期間產生學生希望保留的延伸知識或筆記素材，歸檔前補列於本 Ticket 並另行整理查證；嚴守 `AGENTS.md` 個人筆記編輯權，不操作 `.scratch/.../notes/note-*.md`。
- 互動課程（HTML 短課程、速查頁、練習草稿）與學生個人筆記依學生決定保留於非 `main` 分支的 `.scratch/20261218-concurrency-basics/` 供日後重新上課與複習，不列入正式索引；合併 `main` 前仍須排除 `.scratch/`。

## Acceptance criteria

- [ ] 從六個單元提煉出快速查詢與回憶導向的正式知識文章，歸入 `docs/topics/concurrency/`（含來源脈絡、限制陷阱與官方來源）。
- [ ] 所有正式文章均含 YAML Front Matter（`title`、`tags`）與 `#` 一級標題，標示 `.NET10` 及版本差異（如 `.NET 9+` `System.Threading.Lock`），且 `docs/topics/` 下無文章互連。
- [ ] 共用 Console 示範專案歸入 `samples/concurrency/ConcurrencyBasicsTutorial/`，維持 `net10.0`，建置 0 警告 0 錯誤，各單元與參考解實測通過，不升級其他既有專案。
- [ ] 更新根目錄 `README.md` 的「專案結構」（補上 `concurrency/`）與「主題索引」連結與關鍵詞，不列入任何 `.scratch/` 暫存檔案。
- [ ] 執行 `./scripts/check-kb.ps1` 全數通過（格式、本機連結與錨點、零 `.scratch/` 依賴）。
- [ ] 依學生指示處理 `.scratch/20261218-concurrency-basics/`（預設保留於非 `main` 分支供重溫上課，絕不更動或刪除 `notes/note-*.md`）。

## Notes

`ready-for-agent` 表示歸檔規格已就緒，仍須等待所有阻擋 Ticket（01–06）結案後再開始。只追蹤教材整理狀態，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，集中追蹤整套課程的正式歸檔；尚未開始執行。
