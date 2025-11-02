# 技術決策記錄 (ADR - Architecture Decision Records)



## ADR-001: 採用 Clean Architecture

- **日期**: 2025-01-01

- **狀態**: 已採納

- **理由**: 業務邏輯獨立、可測試性高、未來可擴展

- **影響**: 需要更多檔案和介面，但長期維護成本低



## ADR-002: 使用 Entity Framework Core

- **日期**: 2025-01-01

- **狀態**: 計劃中

- **理由**: 團隊熟悉、支援 Migration、與 .NET 整合好



## ADR-003: Temperature 使用 int（整數）而非 decimal

- **日期**: 2025-01-01

- **狀態**: 已採納

- **理由**: 溫度推薦不需要小數精度，整數足夠且更簡單

- **替代方案**: decimal（被否決，過於複雜）



## ADR-004: 使用 GitHub Actions 而非其他 CI

- **日期**: 2025-01-01

- **狀態**: 已採納

- **理由**: 與 GitHub 整合、免費額度充足、設定簡單

- **替代方案**: Jenkins（過於複雜）、GitLab CI（不用 GitLab）



---



## 測試策略決策



### 測試覆蓋率目標

- Domain Layer: 100%（強制）

- Application Layer: 80%+

- Infrastructure Layer: 60%+（有外部依賴）



### 測試工具選擇

- xUnit: .NET 標準

- FluentAssertions: 可讀性高

- Fine Code Coverage: 即時回饋



---



## 命名規範決策



### 檔案命名

- 英文（避免跨平台編碼問題）

- PascalCase（符合 C# 慣例）



### Commit Message 格式

```

<type>: <description>



type:

- feat: 新功能

- fix: 修正

- docs: 文檔

- test: 測試

- refactor: 重構

```

## ADR-005: TemperatureRange 使用工廠方法

- **日期**: 2025-11-01
- **狀態**: 已採納
- **背景**: 討論是否所有 Value Object 都需要工廠方法
- **決策**: TemperatureRange 使用工廠方法 `FromRange(min, max)`
- **理由**: 
  - 保持與 Temperature 風格一致
  - 未來可能擴展其他建立方式（如 `ForSummer()`, `ForWinter()`）
  - 語意清楚度略有提升
- **Trade-off**: 
  - 優點：風格一致、可擴展
  - 缺點：多一層抽象
- **替代方案**: 公開建構函數（被擱置，保留未來重構選項）
- **影響**: 開發人員需遵循此風格

---

## ADR-006: 測試使用 ErrorCode 而非中文訊息

- **日期**: 2025-11-01
- **狀態**: 已採納
- **背景**: CI 在 ubuntu-latest 上中文訊息出現亂碼
- **決策**: 測試驗證例外時使用 `.Which.ErrorCode.Should().Be("CODE")` 而非 `.WithMessage("*中文*")`
- **理由**:
  - ErrorCode 是英文，跨平台無編碼問題
  - ErrorCode 更穩定，不會因文案調整而失敗
  - ErrorCode 是給程式判斷的，測試這個更精確
- **影響**: 
  - 所有 DomainException 測試都應驗證 ErrorCode
  - 中文訊息仍然重要（給用戶看），但不測試具體內容
- **範例**:
```csharp
  // ✅ 推薦
  act.Should().Throw<DomainException>()
      .Which.ErrorCode.Should().Be("INVALID_TEMPERATURE");
  
  // ❌ 避免
  act.Should().Throw<DomainException>()
      .WithMessage("*絕對零度*");
```

---

## ADR-007: TemperatureRange 允許 Min = Max

- **日期**: 2025-11-01
- **狀態**: 已採納
- **決策**: `TemperatureRange.FromRange(25, 25)` 合法
- **理由**: 
  - 可以表達「只適合特定溫度」的需求
  - 更有彈性
  - 使用 `Min > Max` 而非 `Min >= Max` 驗證
- **範例**: 冰刀鞋只適合 0°C → `FromRange(0, 0)`

---

## ADR-008: ClothingItem 使用 Entity 模式

- **日期**: 2025-11-02
- **狀態**: 已採納 ✨ NEW
- **背景**: 決定 ClothingItem 應該是 Entity 還是 Value Object
- **決策**: ClothingItem 是 Entity
- **理由**:
  - 系統需要追蹤「哪件」衣物
  - 有生命週期（建立 → 使用 → 停用）
  - 有狀態改變（IsActive）
  - 即使屬性完全相同，兩件衣服仍是不同的
- **特徵**:
  - 有唯一 ID（Guid）
  - 可以改變狀態（Deactivate）
  - 比較基於 ID 而非屬性值
- **影響**: 
  - 需要 Repository 持久化
  - 測試焦點在業務邏輯而非相等性

---

## ADR-009: ClothingItem 組合 TemperatureRange

- **日期**: 2025-11-02
- **狀態**: 已採納 ✨ NEW
- **背景**: 決定如何表達「適合溫度」
- **決策**: ClothingItem 組合 TemperatureRange（Value Object）
- **理由**:
  - 封裝溫度範圍業務邏輯（Contains 方法）
  - 避免原始型別氾濫（Primitive Obsession）
  - 提升可重複使用性
  - 提升可測試性（TemperatureRange 已測試）
- **替代方案**: 
  - 方案 A：使用兩個 int（MinTemp, MaxTemp）→ 被否決，邏輯散落
  - 方案 B：使用 Tuple → 被否決，無語意
- **範例**:
```csharp
  // ✅ 好的設計
  public bool IsSuitableFor(Temperature temp)
  {
      return IsActive && SuitableTemperature.Contains(temp);
  }
  
  // ❌ 不好的設計
  public bool IsSuitableFor(int tempCelsius)
  {
      return IsActive && 
             tempCelsius >= MinTemp && 
             tempCelsius <= MaxTemp;
  }
```

---

## ADR-010: Entity 測試策略

- **日期**: 2025-11-02
- **狀態**: 已採納 ✨ NEW
- **背景**: 決定 Entity 的測試範圍和標準
- **決策**: Entity 測試聚焦業務邏輯，最低 80%+ 覆蓋率，建議 100%
- **理由**:
  - Entity 的價值在業務邏輯，而非相等性
  - 不需要測試相等性（由 Guid 自動處理）
  - 不需要測試 HashCode
  - 需要測試所有業務方法
  - 需要測試狀態轉換
  - 需要測試邊界值
- **測試焦點**:
  - ✅ 工廠方法（Create）
  - ✅ 業務規則驗證
  - ✅ 業務邏輯方法
  - ✅ 狀態改變方法
  - ✅ 邊界值和 Null 處理
  - ❌ 相等性比較（不需要）
  - ❌ HashCode（不需要）
- **影響**: ClothingItem 達到 100% 覆蓋率（12 個測試）

---

## ADR-011: 邊界值測試強制要求

- **日期**: 2025-11-02
- **狀態**: 已採納 ✨ NEW
- **背景**: 討論 Code Coverage 100% 是否代表完整測試
- **決策**: 所有範圍判斷必須包含邊界值測試
- **理由**:
  - Code Coverage 不能保證邊界值被測試
  - 邊界值是最容易出錯的地方（off-by-one error）
  - 系統化測試方法提升品質
- **要求**:
  - 範圍判斷：必須測試最小值、最大值
  - 比較運算：必須測試等於、大於、小於
  - Null 處理：必須測試 null 參數
- **範例**（ClothingItem.IsSuitableFor）:
```csharp
  // 必須測試：
  - 範圍內（一般值）✅
  - 低於範圍 ✅
  - 高於範圍 ✅
  - 範圍最小值 ✅ 邊界
  - 範圍最大值 ✅ 邊界
  - IsActive = false ✅
  - Temperature = null ✅
```
- **影響**: 測試數量增加，但品質顯著提升

---

## 設計原則討論

### 工廠方法 vs 建構函數

**何時使用工廠方法**：
- 有多種建立方式（如 Temperature 的 FromCelsius/FromKelvin/FromFahrenheit）
- 需要語意化命名
- 建立邏輯複雜

**何時使用建構函數**：
- 只有一種建立方式
- 參數意義已經很明確
- 追求簡潔

**重點**: 不是「架構文件說要用」，而是「思考為什麼要用」

---

### Entity vs Value Object 判斷

**核心問題**：
1. 系統需要追蹤「哪一個」特定物件嗎？
2. 屬性改變後，還是同一個東西嗎？
3. 兩個屬性完全相同的物件可以互換嗎？

**判斷流程**：
```
需要追蹤（有識別性）→ Entity
不需要追蹤（無識別性）→ Value Object

（與組合關係、是否最小單位無關）
```

**重要洞察**：
- 同一概念可以是 Entity 或 VO（取決於業務需求）
- Weather（狀態描述）→ Value Object
- WeatherRecord（歷史記錄）→ Entity

---

### 測試完整性評估

**Code Coverage 的侷限**：
```
100% Code Coverage ≠ 完整測試

覆蓋率只告訴你：
✅ 哪些程式碼被執行了
✅ 哪些分支被走過了

不能告訴你：
❌ 測試案例是否完整
❌ 邊界條件是否測試
❌ 業務邏輯是否正確
```

**系統化測試方法**：
1. **邊界值分析**（Boundary Value Analysis）
   - 範圍最小值
   - 範圍最大值
   - 超出範圍的值
   
2. **等價類劃分**（Equivalence Partitioning）
   - 每個等價類有代表值
   - 邊界附近的值
   
3. **決策表**（Decision Table）
   - 條件組合完整性
   
4. **測試 ROI**
   - 測試價值 = 發現 Bug 機率 × Bug 成本
   - 測試成本 = 寫測試時間 + 維護成本
   - ROI = 價值 / 成本

---

### 測試驗證策略

**穩定度優先級**：
1. ErrorCode（最穩定）✅
2. 例外類型
3. 業務邏輯結果
4. 訊息內容（最不穩定）❌

**避免測試**：
- 中文訊息（編碼問題）
- 日期格式（區域設定問題）
- 任何與 Culture 相關的內容

---

### TDD 實踐原則

**測試依賴順序**：
```
❌ 錯誤：
測試 A 依賴方法 B
但方法 B 還沒測試

✅ 正確：
先測試並實作方法 B
再讓測試 A 使用方法 B
```

**務實的 TDD 流程**：
```
1. 建立骨架（編譯通過）
2. 寫測試（紅燈）
3. 最小實作（綠燈）
4. 重構（保持綠燈）
```

**何時停止加測試**：
1. Code Coverage 達標？
2. 邊界值都測試？
3. 等價類有代表值？
4. 業務關鍵路徑覆蓋？
5. 測試 ROI > 0？

---

### 批判性思考

**質疑的價值**：
- 質疑工廠方法必要性 → 理解設計模式的適用場景
- 質疑 80% 覆蓋率 → 理解標準的真正含義
- 質疑測試順序 → 理解 TDD 的依賴原則
- 質疑 Code Coverage → 理解測試完整性評估

**從初級到資深的關鍵**：
```
初級：「文件說要這樣做」
資深：「為什麼要這樣做？有更好的方案嗎？」
```