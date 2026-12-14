---
name: git-commit
description: 準備或執行 Git commit、撰寫 commit 訊息時使用；確認提交授權、訊息格式、Agent 署名、staged 範圍與安全禁令。
---

# Git Commit 慣例

跨 repository 共用的預設規範。準備提交或撰寫 commit 訊息時，先檢查目標 repository 的 `docs/agents/git-commit.md`（若存在）與 `AGENTS.md`；若專案定義了覆寫規則（如提交授權例外、自訂 `type` 清單、署名政策、額外檢查或檔案排除），以專案覆寫為準。

載入本技能不代表取得提交授權。

## 何時 commit

- **預設**：使用者明確要求才 `git commit`；未要求則不提交。
- 若專案規範定義了已授權的自動提交情境，依其規則辦理。

## 訊息格式

```text
type: 簡短標題

說明（選填，100 字內，寫為什麼而非逐檔列舉 what）。

Assisted-by: <Agent> - <Model>
```

- **type**：預設採用 Conventional Commits（`feat`、`fix`、`refactor`、`docs`、`chore` 等）；專案若有自訂清單以專案為準。
- **標題與說明**：簡潔明確，與該 repo 近期 `git log` 語氣一致。
- **共同作者 `Co-authored-by`**：
  - **Cursor Agent**：執行 `git commit` 時會自動附加 `Co-authored-by: Cursor <cursoragent@cursor.com>`，訊息中勿重複手寫。
  - **其他平台 Agent**（如 Antigravity、Codex）：不新增 `Co-authored-by`；有人類共同作者時照常保留其歸屬。
- **Agent 與模型備註 `Assisted-by`**（預設策略，專案可覆寫為省略；格式為 `<Agent> - <Model>`）：
  - 能判定工具與模型時寫一行，例如 `Assisted-by: Antigravity - Gemini 4 Neon`、`Assisted-by: Cursor - Gemini 4 Neon`、`Assisted-by: Codex - GPT-5`。
  - 僅能判定工具、無法判定模型時只寫工具名（如 `Assisted-by: Antigravity`）；兩者皆無法判定則省略整行，不猜測也不寫 `Unknown`。
- **歷史整理**：重寫既有 commits 時，依 `organize-branch-commits` skill 移除 Agent 署名，僅保留人類共同作者與非 Agent 的必要 trailer。

## 提交步驟

1. `git status`、`git diff` 確認範圍，並對照近期 `git log` 擬定訊息。
2. 只 `git add` 本次任務相關檔案，禁止 `git add -A` 或 `git add .` 納入無關變更；同時遵守專案的檔案排除與額外檢查（如換行格式、建置產物等）。
3. `git commit` 後再 `git status` 確認成功。
4. Hook 失敗時修正原因並**新建** commit，不要 amend（除非使用者明確要求）。

## 安全禁令

未經使用者明確要求，禁止：

- `git push`（含 force push）
- 修改 `git config`
- `git commit --no-verify` 或略過其他 hook（如 `--no-gpg-sign`）
- `git reset --hard`、`git checkout -- .`、`git clean` 等會丟失內容的破壞性操作
