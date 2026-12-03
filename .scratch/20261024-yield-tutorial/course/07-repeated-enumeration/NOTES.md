# 教材設計備註

- 此目錄為第七單元的教學工作區；`lessons/`、`reference/` 路徑相對於此目錄。樣式與互動元件復用 `../01-list-basics/assets/`，不另建副本；本單元未修改共用元件。
- 程式放在共用專案 `../01-list-basics/YieldTutorial/RepeatedEnumeration.cs`，入口選項 `07`、`07-answer`；Markdown 主線為 `../01-list-basics/yield筆記.md#unit-07`。預設入口仍為 `01`。
- 產生端 `Squares(List<int> source)` 以靜態欄位 `computeCount` 作為可觀察副作用，並在每次進入主體時印出「開始一次新的走訪」。每段情境開始前歸零，段內不歸零，讓第二次列舉的計算編號接著數，證明主體重跑。
  - 情境 1（固定輸入）：值兩次相同，但走訪標記出現兩次、計算 6 次，區分「結果相同」與「沒有重算」。
  - 情境 2（兩次列舉之間 `numbers.Add(4)`）：第二次多出 `16`，說明保存的是 List 參考而非快照。
  - 情境 3（兩個列舉器）：`first` 前進兩次後另取 `second`，`second` 從 `1` 開始，`first` 接著給出 `9`，回應 Ticket「再次取得列舉器不等於沿用上次的進度」。兩者都放在 `using` 中，延續單元 3／6 的清理習慣。
  - 對照（列舉期間 `source.Add(99)`）：獨立段落，以 `try`／`catch (InvalidOperationException)` 接住，只印例外型別名稱，不印本地化的例外訊息。依 Ticket 要求，主範例不在走訪期間修改 List。
- 修改題練習 A（`Remove(2)`、`Add(5)`）修改同一個 List；練習 B（`numbers = new List<int> { 7 }`）只重新指派區域變數，用來釐清「可變輸入」指的是被保存參考所指的物件，對應 C# 規格「以引數值的複本初始化」。
- HTML 預測題使用較短的 `Doubles`，同時複習單元 5 的延遲執行（第一行 `calls=0`）；輸出均為無空白標記以配合共用 `quiz.js`。已在系統 TEMP 的臨時專案實測並刪除臨時目錄。間隔複習題的兩種變化也已實測，結果記於 RESOURCES。
- 三題選擇題選項各為 8、8、6 字，正解位置錯開為 `b`、`a`、`c`。
- 用語只用「列舉器保留進度」「從主體開頭執行」描述外部可觀察行為，不引入規格的 `before`／`suspended` 狀態名稱作為必背術語。
- C# 規格頁的迭代器章節已改為 15.16.x，本單元使用新錨點；第五、六單元的舊錨點失效，記於 RESOURCES 的 Gaps，未在本次修改。
- 專案規範優先：不建立 `learning-records`，瀏覽器練習不寫入儲存空間。
- `teach` 參照指紋（`SKILL.md`、`MISSION-FORMAT.md`、`RESOURCES-FORMAT.md`）於 2026-12-03 核對，皆與相容性基準一致。
