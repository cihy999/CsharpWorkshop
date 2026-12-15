# Git Commit 專案覆寫

本專案的 Git commit 共通流程、安全禁令與署名政策以 [git-commit skill](../../.agents/skills/git-commit/SKILL.md) 為準，並套用以下覆寫：

- **自訂 `type`**（取代預設 Conventional Commits，依主要變更選一個）：
  - `docs`：`docs/topics/` 正式文章的新增、修訂、搬移
  - `sample`：`samples/` 可執行範例
  - `course`：`.scratch/` 內的課程教材、示範、測驗題與解答，以及 spec、map、issues 等任務追蹤檔
  - `notes`：`.scratch/.../notes/note-*.md` 學生個人筆記（僅在學生明確要求提交時使用）
  - `index`：README 主題索引、關鍵詞與連結維護
  - `skills`：`.agents/`、AGENTS.md、`docs/agents/` 等 AI 工具設定與規則
  - `chore`：雜項（如 `.gitignore`、格式、依賴）
- **標題與連動更新**：
  - 標題用繁體中文，以主題名稱描述（例：`docs: 新增 yield 迭代器筆記`、`sample: 補上 Events 比較範例`、`index: 同步 Delegates 範例連結`）。
  - 搬移文章或範例時，連同 README 索引與連結的更新放在同一個 commit。
- **檔案排除與個人筆記**：
  - 不得提交 `bin/`、`obj/`、`.vs/` 等建置產物；發現未被忽略時先回報學生。
  - `.scratch/.../notes/note-*.md` 為學生個人筆記，Agent 不 `git add`，除非學生明確要求提交；此時使用 `notes` type，且不與其他類型的變更混在同一個 commit。
- **分支限制**：
  - `.scratch/` 內容只提交到非 `main` 分支；不直接在 `main` 提交 `.scratch/` 檔案（規則見 [kb-rules.md](kb-rules.md)）。
