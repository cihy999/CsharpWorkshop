# 06: 怎麼避免鎖越寫越卡或 Deadlock？如何完整修正並發案例？

Status: claimed
Category: enhancement

**What to build:** 完成單元 06（整合實戰）的教材、示範、互動短課程與速查頁，涵蓋臨界區設計原則、可安全退出的雙鎖 Deadlock 示範與固定加鎖順序解法、鎖內不可 `await` 的原因預告，並以綜合案例串聯整門課（迴圈捕獲變數＋共享狀態鎖定保護）。

Blocked by: 01, 04, 05

**相依課程 Ticket：** [01](01-captured-variables.md)、[04](04-lock-and-antipatterns.md)、[05](05-monitor-and-dotnet-lock.md)

## 目標

能識別巢狀鎖造成 Deadlock 的成因並以固定加鎖順序修正，知道為何臨界區應保持簡短且不能在 `lock` 內使用 `await`，並能獨立修補一個同時含閉包捕獲陷阱與 Race Condition 的綜合並發案例。

## 先備知識

單元 01（閉包捕獲變數）、單元 03–05（Race Condition、臨界區段、`lock` 反模式、`Monitor` 與 `.NET 10` `System.Threading.Lock`）。

## 講解範圍

- 臨界區要短：只把真正讀寫共享狀態的步驟放進鎖內，避免在鎖內做耗時 I/O 或無關計算造成全體排隊。
- 巢狀鎖 Deadlock：兩條執行緒以相反順序鎖定資源 A 與資源 B 造成互相等待；標準解法為「全域一致的加鎖順序」（例如依固定 Id 排序後再加鎖）。
- 鎖內不可 `await` 的規則預告：說明 `lock`（含 `Monitor` 與 `System.Threading.Lock`）與特定執行緒綁定且編譯器禁止在 `lock` 區塊內使用 `await`（CS1996）；跨 `await` 的協調將由後續課程的 `SemaphoreSlim` 處理。
- 綜合實戰案例：模擬多筆並發請求（以迴圈啟動多任務，含捕獲變數地雷）同時對帳戶／玩家發放一次性獎勵或執行轉帳（含 Race Condition 與錯誤鎖對象），完整重構為安全版本（提供傳統 `object` 鎖與 `.NET 10` `System.Threading.Lock` 對照）。

## 示範

1. 可觀測且安全退出的雙鎖 Deadlock 示範：以兩把 `System.Threading.Lock`（或 `Monitor.TryEnter`）搭配明確逾時（例如 300ms）模擬 A→B 與 B→A 互等，印出偵測到互等逾時而不卡死終端機；再以「固定順序加鎖」示範雙方皆順利完成。
2. 綜合案例前後對照：Before（迴圈捕獲錯誤＋未正確鎖定導致重複發放／錯亂）vs After（區域變數複製＋正確臨界區與鎖定）。

## 練習與解答

依「簡短說明 → 範例 → 預測輸出 → 執行觀察 → 修改練習」編排；解答置於題目後預設收合區段。包含 Deadlock 成因與 CS1996 解釋題、綜合案例問題診斷預測題，以及讓學生一次修補捕獲變數、共享狀態鎖定與加鎖順序的綜合修改練習。

## Acceptance criteria

- [ ] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `06` 與 `06-answer`，Deadlock 示範具逾時保護能安全結束不卡死，綜合案例修正後不變量全部通過。
- [ ] 單元 06 教材、HTML 短課程與速查頁集中於 `course/06-deadlock-and-integration/`，沿用 `course/assets/`。
- [ ] 清楚涵蓋臨界區要短、雙鎖 Deadlock 與固定加鎖順序、以及 `lock` 內不可 `await`（CS1996）的簡明預告。
- [ ] 綜合案例完整串聯單元 01（捕獲變數）與單元 03–05（Race Condition、臨界區、正確鎖定與 `.NET 10` `Lock`）。
- [ ] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [ ] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [ ] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 06 在暫存區內可用並通過最後驗收即可結案；六個主線單元全數結案後，由 [Ticket 07](07-publish-course.md) 執行正式歸檔。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
- 2026-12-22：認領並完成單元 06 備課（狀態維持 `claimed`，尚未執行最後驗收結案）。
  - 已擴充共用 `net10.0` Console 專案 `course/sample/ConcurrencyBasicsTutorial/`（新增 `DeadlockAndIntegration.cs`，更新 `Program.cs` 與 `README.md` 支援 `06` 與 `06-answer`），並於 `course/06-deadlock-and-integration/` 建立單元 06 教材（`deadlock-and-integration.md`、`lessons/0001-deadlock-and-integration.html`、`reference/deadlock-and-integration.html`、`MISSION.md`、`NOTES.md`、`RESOURCES.md`），沿用 `course/assets/`。
  - **建置與程式執行檢查（通過）**：`dotnet build` 0 警告 0 錯誤；已從 repo 根目錄與專案目錄實測預設入口、`06` 與 `06-answer`。實測示範 1（1A 鎖內 60 ms 準備約 `263 ms` vs 1B 移出鎖外約 `67 ms`，完成數皆為 `4`）；示範 2A 相反鎖序於 `300 ms` 逾時安全退出（`taskAB 逾時=True`、`taskBA 逾時=True`），示範 2B 依帳戶 `Id` 由小到大加鎖雙向轉帳全部完成且餘額精準為 `A=950`、`B=1,050`、總額 `2,000`；示範 3A（Before）重現編號全為 `6` 與多條執行緒同時通過 `!IsClaimed` 重複發放，3B（`object` 鎖）與 3C（`.NET 10` `Lock`）排序後編號皆為 `[0, 1, 2, 3, 4, 5]`、發放 `1` 次、餘額 `500`、`IsClaimed=True`；`06-answer` 驗證 6 筆雙向轉帳無 Deadlock 完成（`CompletedTransfers = 6`）、編號 `[0, 1, 2, 3, 4, 5]`、`Alice=1,000`、`Bob=1,000`、總額 `2,000`。
  - **互動邏輯與本機連結檢查（通過）**：Node.js 驗證 `lessons/0001-deadlock-and-integration.html` 全數 4 組測驗表單（3 組單選正誤／未作答＋1 組 `C D A L` 綜合地雷診斷填空，含空白／逗號／頓號／換行與大小寫容錯，共 20 項互動斷言）；檢查 7 份 HTML／Markdown 共 23 處本機連結與錨點全數有效；`teach/SKILL.md` 指紋已核對並記入 `NOTES.md`。
  - **未執行項目**：本輪未在實際瀏覽器開啟 HTML 進行視覺排版與手動點擊檢查（待學生上課／最後驗收時確認）。本單元維持暫存教材，未加入根目錄 `README.md` 正式索引。
