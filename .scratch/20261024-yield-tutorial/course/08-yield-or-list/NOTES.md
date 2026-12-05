# 教材設計備註

- 此目錄為第八單元的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄。樣式與互動元件復用 `../01-list-basics/assets/`，不另建副本；本單元未修改共用元件。
- 程式放在共用專案 `../01-list-basics/YieldTutorial/YieldOrList.cs`，入口選項 `08`、`08-answer`；Markdown 主線為 `../01-list-basics/yield筆記.md#unit-08`。預設入口仍為 `01`。
- 同一小型整數需求「將來源清單的每個整數乘以 10」，同時提供 `MultiplyByTenYield(List<int> source)` 與 `MultiplyByTenList(List<int> source)` 兩個產生端，以 `computeCount` 觀察實際計算次數，不以微秒計時做效能宣稱：
  - 比較 1（只取第 1 個元素就 `break`）：`yield` 算 1 次，先建 `List<int>` 算 4 次。
  - 比較 2（完整走訪兩次）：直接對同一個 `yield` 序列走訪兩次算 8 次；先呼叫 `.ToList()` 再走訪兩次只算 4 次，且計算全部發生在 `ToList()` 當下。
  - 比較 3（`ToList()` 保存整數結果後修改來源 `mutableSource.Add(4)`）：走訪 `snapshot` 仍為 10、20、30，計算次數維持 3 次。同時在教材與速查表明確區分「保存輸出元素（本例為值型別 `int`）」與「深層複製來源物件」：元素若是參考型別，`List<T>` 只複製參考，不提供通用深拷貝保證。
- 成本與配置前提：明確指出呼叫 `yield` 迭代器仍會配置編譯器產生的可列舉／列舉器物件，並非零配置，也不是永遠更快；只取部分元素或避免建立大型中介清單時常有優勢，但需多次走訪、索引存取或穩定快照時，先實體化成 `List<T>` 往往更合適。
- HTML 預測題使用較短的 `AddOne`（`A=0 B=3 S2 S3 S4 C=3`），同時串聯延遲執行（`A=0`）、`ToList()` 立即消費（`B=3`）、保存整數結果不受後續 `nums.Add(4)` 影響（`S2 S3 S4`）以及走訪清單不再重算（`C=3`）。已於系統 TEMP 臨時專案以 `net10.0` 實測並刪除臨時目錄。
- 三題選擇題選項均為 9 字，正解位置錯開為 `c`、`b`、`a`。
- 修改題要求將重複使用 `MultiplyByTenYield(numbers)`（先加總、來源 `Add(4)`、再印出）的消費端改為先呼叫 `.ToList()` 保存結果，並同時讀出 `saved.Count` 與 `saved[0]`，觀察計算次數從未保存時的 7 次降為 3 次，且兩次使用結果一致。
- 專案規範優先：不建立 `learning-records`，瀏覽器練習不寫入儲存空間。
- `teach` 參照指紋（`SKILL.md`、`MISSION-FORMAT.md`、`RESOURCES-FORMAT.md`）於 2026-12-05 核對，皆與相容性基準一致。
