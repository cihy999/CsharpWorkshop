# 04: 怎麼用 `lock` 保護臨界區段？為什麼不能鎖 `this` 或字串？

Status: ready-for-agent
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

- [ ] 共用 Console 專案 `ConcurrencyBasicsTutorial` 支援 `04` 與 `04-answer`，可建置並驗證加鎖後的不變量（僅轉帳一次、計數精準）。
- [ ] 單元 04 教材、HTML 短課程與速查頁集中於 `course/04-lock-and-antipatterns/`，沿用 `course/assets/`。
- [ ] 清楚說明三大反模式、實例鎖 vs 靜態鎖與 `readonly` 的必要性。
- [ ] 包含解釋題判準、預測題與可執行修改題參考解，敘述與實測結果一致。
- [ ] 技術敘述查證 Microsoft Learn 官方文件，更新 `RESOURCES.md`。
- [ ] 本機連結、錨點與執行指令檢查通過；不加入根目錄 `README.md` 正式索引。

## 結案範圍

本 Ticket 完成單元 04 在暫存區內可用並通過最後驗收即可結案；正式歸檔由 [Ticket 07](07-publish-course.md) 追蹤。

## Notes

課程 Ticket 追蹤教材工作，不記錄學生學習進度。

## Comments

- 2026-12-18：依已確認的 [map.md](../map.md) 與 [spec.md](../spec.md) 建立，狀態 `ready-for-agent`。
