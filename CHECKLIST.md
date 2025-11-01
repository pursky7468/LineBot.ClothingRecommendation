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
- [x] 相等性測試：4 個
- [x] HashCode 測試：2 個
- [x] 業務邏輯測試：5 個
- [x] 邊界值測試：5 個
- [x] 總計：21 個測試，100% 覆蓋率

#### Code Review
- [x] 依賴方向正確
- [x] 命名符合業務語言
- [x] 錯誤訊息清楚
- [x] 本地測試全過
- [x] Fine Code Coverage 100%

#### Git 提交
- [x] Commit message 清楚
- [x] Push 成功
- [x] CI 通過（修正中文編碼問題後）
- [x] PROGRESS.md 已更新
- [x] DECISIONS.md 已更新