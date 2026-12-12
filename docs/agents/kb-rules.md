# 知識庫維護與暫存工作區規則

本文件供維護知識庫與 Agent 工作流程使用；專案目錄結構與查詢索引見根目錄 [README.md](../../README.md)。

## 分類與文章維護規則

- **依領域歸檔**：文章依主要主題放入 `docs/topics/<領域>/`；跨主題內容只保留一份，由 [README.md](../../README.md) 索引提供查詢入口。以知識名稱分類，不以教材章節或學習階段建立主目錄。
- **範例歸檔**：可執行範例一律放入 `samples/<領域>/`，依主要概念選領域；多專案 solution 連同相依專案整組保存。
- **索引同步**：新增或搬移文章與範例時，同步維護根目錄 [README.md](../../README.md) 的主題索引、關鍵詞、相對連結與專案參照。
- **既有舊筆記**：現有筆記維持原文；內容拆分、合併、技術修訂與框架升級另行處理。既有題目與作答保留在原文章內，不據此建立學習進度。
- **正式文章格式（新增或重整時）**：
  - 以**快速查詢與回憶知識**為目的（不收錄互動課程、預測題或練習流程）。
  - 使用主題名稱作為檔名（避免 `#` 等需轉義字元）。
  - 開頭固定含 YAML Front Matter（`title`、`tags`）與 `#` 一級標題，以相容 HackMD 與 GitHub。
  - 內容聚焦概念摘要、精簡範例、限制陷阱與官方來源。
  - 版本差異以 `tags`（如 `.NET10`）標記，僅在涉及特定版本實作細節的段落附註版本，不於正文另寫驗證日期（時間由 Git 歷史記錄）。
  - 單篇過長時按主題拆分；`docs/topics/` 下的正式筆記彼此不互連，跨主題導覽統一由根目錄 `README.md` 提供。
- **來源與指南**：教材來源保留於原文章。日後有獨立字幕或來源文件時放入 `docs/references/`；跨主題的問題解法放入 `docs/guides/`。有實際內容時再建立目錄。
- **發布基準**：以 repo 內容作為主要版本，HackMD 作為發布副本。
- **領域擴充**：後續可依實際內容增加 `concurrency`、`networking`、`data`、`operations` 等領域，涵蓋並發、網路、資料一致性與效能營運；不預先建立空目錄或學習進度表。

## 暫存工作區規則（`.scratch/`）

以下是 CsharpWorkshop 的擴充規則，與 tracker 設定分開維護。

- **任務追蹤與暫存**：任務、規格、狀態、討論與相依關係以 `.scratch/` 下的 Local Markdown 檔案追蹤，檔案配置見 [issue-tracker.md](issue-tracker.md)；同一工作目錄也可存放處理中的課程教材、示範專案與暫時筆記。
- **目錄命名**：每個工作目錄使用 `.scratch/YYYYMMDD-<feature-slug>/`，日期採建立當天（Asia/Taipei），例如 `.scratch/20261024-yield-tutorial/`。tracker 文件中的 `<feature-slug>` 或 `<effort>` 在本專案皆使用含日期前綴的目錄名稱。
- **分支策略**：`.scratch/` 可以 commit 到非 `main` 分支，因此不加入 `.gitignore`。合併進 `main` 前，檢查合併結果，確保不包含 `.scratch/` 下的檔案；分支中的 Git 歷史可以保留。
- **跨裝置同步**：跨裝置接續工作時，先 commit 並 push 工作分支，再於另一台裝置取得同一分支；未提交或僅存在本機的內容不會隨 Git 同步。
- **課程歸檔與保留**：整理完成後，從課程內容提煉正式知識文章歸入 `docs/topics/`，可執行示範專案移入 `samples/`，同步更新 `README.md` 索引與連結。互動課程（HTML 短課程、練習題、草稿）與學生個人筆記可保留於非 `main` 分支的 `.scratch/` 供日後重新上課與複習，不列入正式知識庫索引；合併進 `main` 時仍須排除 `.scratch/` 檔案。若後續決定清理暫存工作區，Agent 的操作限制與個人筆記保護見 [AGENTS.md](../../AGENTS.md#personal-notes)。

## 自動檢查

歸檔或修改正式文件、索引與範例後，執行 `./scripts/check-kb.ps1`（CI 對應 `.github/workflows/check-kb.yml`），驗證：

1. `docs/topics/` 所有文章皆含 YAML Front Matter（`title`、`tags`）、`#` 一級標題，且無文章間互連。
2. `README.md`、`docs/topics/` 與 `samples/*/README.md` 的所有本機連結與錨點有效，且正式檔案無 `.scratch/` 參照。
