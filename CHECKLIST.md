# 開發檢查清單



## 📦 實作 Value Object 檢查清單



每次實作新的 Value Object 時，請確認：



### 設計階段

- [ ] 確認這個概念應該是 Value Object（無識別性、值相等）

- [ ] 確認包含哪些屬性

- [ ] 確認有哪些業務規則需要驗證

- [ ] 確認邊界值（最大、最小、特殊值）



### 實作階段

- [ ] 繼承 `ValueObject` 基礎類別

- [ ] 所有屬性使用 `private set`（不可變）

- [ ] 使用私有建構函數

- [ ] 提供靜態工廠方法（如 `FromXxx`）

- [ ] 在建構函數中驗證業務規則

- [ ] 實作 `GetEqualityComponents()`

- [ ] 拋出 `DomainException`（不是一般 Exception）



### 測試階段

- [ ] **建立測試**：有效輸入 → 成功建立

- [ ] **建立測試**：無效輸入 → 拋出例外

- [ ] **建立測試**：邊界值測試

- [ ] **相等性測試**：相同值 → 相等

- [ ] **相等性測試**：不同值 → 不相等

- [ ] **相等性測試**：與 null 比較

- [ ] **HashCode 測試**：相等物件有相同 HashCode

- [ ] **HashCode 測試**：多次呼叫返回相同值

- [ ] 測試覆蓋率 **100%**



### Code Review 階段

- [ ] 檢查依賴方向（Domain 無外部依賴）

- [ ] 檢查命名是否符合業務語言

- [ ] 檢查錯誤訊息是否清楚

- [ ] 執行本地測試全部通過

- [ ] Fine Code Coverage 顯示 100%



### Git 提交階段

- [ ] Commit message 清楚（feat: Add Xxx Value Object）

- [ ] Push 到 GitHub

- [ ] 確認 CI 通過

- [ ] 更新 PROGRESS.md



---



## 🏛️ 實作 Entity 檢查清單



每次實作新的 Entity 時，請確認：



### 設計階段

- [ ] 確認這個概念應該是 Entity（有識別性、生命週期）

- [ ] 確認是否為聚合根（Aggregate Root）

- [ ] 確認包含哪些 Value Objects

- [ ] 確認有哪些業務方法



### 實作階段

- [ ] 有唯一識別 `Id`（通常是 `Guid`）

- [ ] 所有屬性使用 `private set`

- [ ] 使用私有建構函數

- [ ] 提供靜態 `Create` 工廠方法

- [ ] 業務邏輯封裝在方法中（不是 public setter）

- [ ] 使用 Value Objects（不是原始型別）

- [ ] 驗證不變性約束（Invariants）



### 測試階段

- [ ] **建立測試**：Create 方法成功建立

- [ ] **建立測試**：無效參數 → 拋出例外

- [ ] **業務邏輯測試**：每個 public 方法都測試

- [ ] **業務邏輯測試**：驗證狀態改變正確

- [ ] **不變性測試**：違反業務規則 → 拋出例外

- [ ] 測試覆蓋率 **> 90%**



### Code Review 階段

- [ ] 檢查是否正確使用 Value Objects

- [ ] 檢查業務邏輯是否在 Entity 內部

- [ ] 檢查是否有資料庫、UI 等外部依賴（不應該有）

- [ ] 執行本地測試全部通過



### Git 提交階段

- [ ] Commit message 清楚

- [ ] Push 並確認 CI 通過

- [ ] 更新 PROGRESS.md



---



## 🎯 實作 Use Case (Handler) 檢查清單



### 設計階段

- [ ] 確認輸入（Command/Query）

- [ ] 確認輸出（DTO）

- [ ] 確認需要哪些 Repository

- [ ] 確認需要哪些 Domain Service



### 實作階段

- [ ] 實作 `IRequest<TResponse>`

- [ ] Command/Query 只包含原始型別或 DTO

- [ ] Handler 實作 `IRequestHandler<TRequest, TResponse>`

- [ ] 使用 Repository 介面（不是具體實作）

- [ ] 呼叫 Domain 方法（不是直接修改屬性）

- [ ] 使用 `IUnitOfWork` 管理交易



### 測試階段

- [ ] Mock 所有外部依賴

- [ ] 測試成功路徑（Happy Path）

- [ ] 測試失敗路徑（Error Cases）

- [ ] 驗證 Repository 被正確呼叫

- [ ] 測試覆蓋率 **> 80%**



---



## 🧪 測試品質檢查清單



### 測試命名

- [ ] 使用 `MethodName\_Scenario\_ExpectedResult` 格式

- [ ] 或使用 `Given\_When\_Then` 格式

- [ ] 名稱清楚表達測試意圖



### 測試結構

- [ ] 使用 AAA 模式（Arrange-Act-Assert）

- [ ] 每個測試只驗證一件事

- [ ] 不包含邏輯分支（if/else）

- [ ] 不依賴其他測試（獨立性）



### 測試覆蓋

- [ ] 正向測試（應該成功的）

- [ ] 負向測試（應該失敗的）

- [ ] 邊界值測試

- [ ] 特殊情況測試（null, empty, etc.）



### 斷言品質

- [ ] 使用 FluentAssertions（可讀性高）

- [ ] 斷言具體值（不是只檢查 not null）

- [ ] 錯誤訊息清楚



---



## 🔄 每日開發流程檢查清單



### 開始開發前

- [ ] `git pull`（確保最新）

- [ ] 執行測試確認環境正常

- [ ] 查看 PROGRESS.md 確認今天目標



### 開發過程中

- [ ] 遵循 TDD：Red → Green → Refactor

- [ ] 每個功能完成立即 commit

- [ ] 定期執行測試

- [ ] 查看 Code Coverage



### 完成後

- [ ] 所有測試通過

- [ ] Code Coverage 達標

- [ ] 更新 PROGRESS.md

- [ ] Git commit（清楚的 message）

- [ ] Git push

- [ ] 確認 CI 通過



---



## 📊 Code Review 檢查清單



### 架構檢查

- [ ] 依賴方向正確（外層 → 內層）

- [ ] Domain 無外部依賴

- [ ] 使用介面定義抽象



### 程式碼品質

- [ ] 命名清楚（使用業務語言）

- [ ] 方法單一職責

- [ ] 遵循 SOLID 原則

- [ ] 沒有重複程式碼



### 測試品質

- [ ] 測試覆蓋率達標

- [ ] 測試名稱清楚

- [ ] 測試獨立性

- [ ] 測試可讀性



---



## 🚀 發布前檢查清單



### 功能完整性

- [ ] 所有計劃功能已實作

- [ ] 所有測試通過

- [ ] CI/CD 全部通過

- [ ] Code Coverage 達標



### 文檔完整性

- [ ] README.md 已更新

- [ ] PROGRESS.md 已更新

- [ ] API 文檔已更新（如果有）

- [ ] CHANGELOG.md 已更新（如果有）



### 品質檢查

- [ ] 無明顯 Bug

- [ ] 效能可接受

- [ ] 安全性檢查通過

- [ ] 程式碼已 Review



---



## 💡 使用方式



**每次開始新功能前：**

1. 打開這個檔案

2. 複製相關的檢查清單到筆記

3. 逐項確認

4. 全部完成後才進入下一個功能



**這確保每個功能都有相同的品質標準！**



---



## 📝 範例：實作 TemperatureRange 的檢查過程

```

實作 TemperatureRange Value Object



設計階段：

☑ 確認是 Value Object

☑ 屬性：MinCelsius, MaxCelsius

☑ 規則：Min < Max, 都要 >= -273

☑ 邊界：-273, 相等溫度



實作階段：

☑ 繼承 ValueObject

☑ private set

☑ 私有建構函數

☑ 靜態工廠：FromRange(min, max)

☑ 驗證規則

☑ GetEqualityComponents()

☑ 拋出 DomainException



測試階段：

☑ 有效範圍 → 成功

☑ Min > Max → 例外

☑ Min < -273 → 例外

☑ 邊界測試

☑ 相等性測試

☑ HashCode 測試

☑ 覆蓋率 100%



完成！✅

```

---

## ✅ 已完成驗證記錄

### TemperatureRange Value Object (2025-11-01)

#### 設計階段
- [x] 確認是 Value Object
- [x] 確認屬性：MinCelsius, MaxCelsius
- [x] 確認業務規則：>= -273, Min <= Max
- [x] 確認邊界值：-273, Min = Max

#### 實作階段
- [x] 繼承 ValueObject
- [x] private set
- [x] 私有建構函數
- [x] 靜態工廠方法 FromRange
- [x] 驗證規則
- [x] GetEqualityComponents()
- [x] 拋出 DomainException

#### 測試階段
- [x] 建立測試：5 個
- [x] 相等性測試：5 個（含 DifferentMinValues）
- [x] HashCode 測試：2 個
- [x] 業務邏輯測試：5 個
- [x] 總計：17 個測試，100% 覆蓋率

#### Code Review
- [x] 依賴方向正確
- [x] 命名符合業務語言
- [x] 錯誤訊息清楚
- [x] 本地測試全過
- [x] Fine Code Coverage 100%

#### Git 提交
- [x] Commit message 清楚
- [x] Push 成功
- [x] CI 通過
- [x] PROGRESS.md 已更新
- [x] DECISIONS.md 已更新

---

### ClothingItem Entity (2025-11-02) ✨ NEW

#### 設計階段
- [x] 確認是 Entity（有識別性、生命週期）
- [x] 確認屬性：Id, Name, Category, SuitableTemperature, PrimaryColor, IsActive
- [x] 確認組合 Value Objects：TemperatureRange
- [x] 確認業務方法：IsSuitableFor, Deactivate
- [x] 確認業務規則：Name 不可空、TemperatureRange 不可空
- [x] 確認邊界值：溫度範圍邊界、Null 處理

#### 實作階段
- [x] 有唯一 ID（Guid）
- [x] 所有屬性 private set
- [x] 私有建構函數
- [x] 靜態工廠方法 Create
- [x] 業務邏輯封裝在方法中（不是 setter）
- [x] 組合 Value Objects（TemperatureRange）
- [x] 驗證業務規則
- [x] 拋出 DomainException

#### 測試階段
- [x] 建立測試：3 個（正常、無效 Name、Null TemperatureRange）
- [x] 業務規則測試：2 個
- [x] IsSuitableFor 測試：7 個
  - [x] 範圍內
  - [x] 低於範圍
  - [x] 高於範圍
  - [x] 範圍最小值（邊界）
  - [x] 範圍最大值（邊界）
  - [x] IsActive = false
  - [x] Temperature = null
- [x] Deactivate 測試：2 個（設定 false、冪等性）
- [x] 總計：12 個測試，100% 覆蓋率

#### Code Review
- [x] Entity 有 Id
- [x] 使用私有建構函數
- [x] 使用工廠方法 Create
- [x] 組合 Value Objects（TemperatureRange）
- [x] 業務邏輯在方法內（不是 public setter）
- [x] 所有測試通過
- [x] 邊界值完整測試
- [x] Null 防禦測試

#### Git 提交
- [x] Commit message 清楚
- [x] Push 成功
- [x] CI 通過
- [x] PROGRESS.md 已更新
- [x] DECISIONS.md 已更新
- [x] CHECKLIST.md 已更新

---

---

### User Entity (2025-11-03) ✨ NEW

#### 設計階段
- [x] 確認是 Entity（有識別性、生命週期）
- [x] 確認是 Aggregate Root（未來可能控制 UserPreference）
- [x] 確認屬性：Id, LineUserId, DisplayName, Location, CreatedAt, UpdatedAt
- [x] 確認業務方法：UpdateDisplayName, UpdateLocation
- [x] 確認業務規則：LineUserId 不可空、DisplayName 不可空、Location 可選
- [x] 確認時間戳記設計：CreatedAt（建立時間）、UpdatedAt（最後更新時間）
- [x] 確認外部識別碼：Id（內部）vs LineUserId（外部整合）

#### 實作階段
- [x] 有唯一 ID（Guid）
- [x] 有外部識別碼（LineUserId - LINE 平台整合）
- [x] 所有屬性 private set
- [x] 私有建構函數
- [x] 靜態工廠方法 Create
- [x] 業務邏輯封裝在方法中（UpdateDisplayName, UpdateLocation）
- [x] 時間戳記追蹤（CreatedAt, UpdatedAt）
- [x] 使用 UTC 時間（避免時區問題）
- [x] 驗證業務規則（LineUserId、DisplayName 必填）
- [x] 拋出 DomainException

#### 測試階段
- [x] 建立測試：4 個
  - [x] Create_ValidInput（正常建立）
  - [x] Create_InvalidLineUserId（Theory × 3）
  - [x] Create_InvalidDisplayName（Theory × 3）
- [x] 業務邏輯測試：9 個
  - [x] UpdateDisplayName_ValidName（正常更新）
  - [x] UpdateDisplayName_InvalidName（Theory × 3）
  - [x] UpdateLocation_ValidLocation（正常更新）
  - [x] UpdateLocation_UpdatesTimestamp（時間戳記更新）
- [x] 總計：7 個測試方法，展開成 13 筆測試案例，100% 覆蓋率

#### Code Review
- [x] Entity 有唯一 Id
- [x] 有外部識別碼（LineUserId）
- [x] 使用私有建構函數
- [x] 使用工廠方法 Create
- [x] 業務邏輯在方法內（不是 public setter）
- [x] 時間戳記正確更新
- [x] 使用 UTC 時間
- [x] 所有測試通過
- [x] Theory 測試正確展開（3 × InlineData）
- [x] BeCloseTo 正確處理時間比較

#### Git 提交
- [x] Commit message 清楚
- [x] Push 成功
- [x] CI 通過
- [x] PROGRESS.md 已更新
- [x] DECISIONS.md 已更新
- [x] CHECKLIST.md 已更新

#### 特殊學習點
- [x] 理解 Theory vs Fact（測試數量計算）
- [x] 理解時間戳記設計（CreatedAt = UpdatedAt 在建立時）
- [x] 理解 UTC 時間的重要性（避免時區問題）
- [x] 理解可選欄位設計（Location 可為 null）
- [x] 理解業務規則文檔化（TODO 標記）
- [x] 批判性思考：質疑業務規則來源

## 📊 測試完整性評估檢查清單（新增）✨

### Level 1: 基本測試（必須）
- [ ] Code Coverage > 80%（Entity）/ 100%（Value Object）
- [ ] 正常流程測試（Happy Path）
- [ ] 主要錯誤情況（Error Cases）
- [ ] 業務規則驗證

### Level 2: 邊界值測試（應該）
- [ ] 範圍最小值
- [ ] 範圍最大值
- [ ] 剛好超出範圍的值
- [ ] Null 值處理

### Level 3: 等價類測試（應該）
- [ ] 每個等價類有代表值
- [ ] 邊界附近的值
- [ ] 無效輸入類別

### Level 4: 狀態測試（Entity 專用）
- [ ] 狀態轉換正確
- [ ] 不變性約束（Invariants）
- [ ] 冪等性（如果適用）

### Level 5: 組合測試（如果有組合）
- [ ] 組合 Value Objects 正確運作
- [ ] 依賴方法被正確呼叫
- [ ] 邊界情況組合

### Level 6: 防禦性測試（建議）
- [ ] Null 參數處理
- [ ] ArgumentNullException
- [ ] ArgumentException

---

## 🎯 TDD 實踐檢查清單（新增）✨

### 紅燈階段（Red）
- [ ] 測試先寫
- [ ] 測試會失敗（真正的紅燈，不是編譯錯誤）
- [ ] 測試失敗原因正確
- [ ] 測試命名清楚（Method_Scenario_ExpectedResult）

### 綠燈階段（Green）
- [ ] 寫最小實作讓測試通過
- [ ] 不過度設計
- [ ] 所有測試都通過
- [ ] 編譯無警告

### 重構階段（Refactor）
- [ ] 消除重複程式碼
- [ ] 改善命名
- [ ] 提取方法/類別
- [ ] 測試仍然通過
- [ ] 覆蓋率沒有下降

### 測試依賴檢查
- [ ] 測試不依賴未測試的方法
- [ ] 測試順序正確（簡單 → 複雜）
- [ ] 測試獨立性（可單獨執行）

---

## 📈 測試品質標準（新增）✨

### 測試命名
- [ ] 使用 `MethodName_Scenario_ExpectedResult` 格式
- [ ] 名稱清楚表達測試意圖
- [ ] 避免技術術語，使用業務語言

### 測試結構
- [ ] 使用 AAA 模式（Arrange-Act-Assert）
- [ ] 每個測試只驗證一件事
- [ ] 不包含邏輯分支（if/else）
- [ ] 不依賴其他測試（獨立性）
- [ ] Arrange 區塊準備充分
- [ ] Act 區塊只有一行呼叫
- [ ] Assert 區塊驗證充分

### 斷言品質
- [ ] 使用 FluentAssertions（可讀性高）
- [ ] 斷言具體值（不是只檢查 not null）
- [ ] 錯誤訊息清楚
- [ ] 驗證 ErrorCode 而非中文訊息

### 測試覆蓋
- [ ] 正向測試（應該成功的）
- [ ] 負向測試（應該失敗的）
- [ ] 邊界值測試
- [ ] 特殊情況測試（null, empty, etc.）

---

## 🔍 Code Review 檢查清單（強化）✨

### 架構檢查
- [ ] 依賴方向正確（外層 → 內層）
- [ ] Domain 無外部依賴
- [ ] 使用介面定義抽象
- [ ] Entity 有識別性（Id）
- [ ] Value Object 不可變

### Entity 特定檢查
- [ ] 有唯一 ID（Guid）
- [ ] 使用私有建構函數
- [ ] 使用工廠方法創建
- [ ] 業務邏輯封裝在方法中
- [ ] 不暴露 public setter
- [ ] 正確組合 Value Objects

### Value Object 特定檢查
- [ ] 繼承 ValueObject 基礎類別
- [ ] 所有屬性 private set
- [ ] 實作 GetEqualityComponents()
- [ ] 有靜態工廠方法（如需要）
- [ ] 不可變性（immutable）

### 程式碼品質
- [ ] 命名清楚（使用業務語言）
- [ ] 方法單一職責
- [ ] 遵循 SOLID 原則
- [ ] 沒有重複程式碼
- [ ] 錯誤處理完整

### 測試品質
- [ ] 測試覆蓋率達標
- [ ] 測試命名清楚
- [ ] 測試獨立性
- [ ] 測試可讀性
- [ ] 邊界值完整
- [ ] Null 處理完整