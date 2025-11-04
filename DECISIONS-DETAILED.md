# 技術決策詳細記錄

> 此檔案保存所有設計決策的完整討論過程
> 不刪除任何資訊，用於深入理解「為什麼」

**快速索引**: 請見 `DECISIONS.md`

---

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
---

## ADR-012: User 作為 Aggregate Root

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: 決定 User 的定位和職責範圍
- **決策**: User 是 Aggregate Root，但當前階段不控制其他 Entity
- **理由**:
  - 未來可能控制 UserPreference（1-to-1 關係）
  - 符合「先簡單再複雜」的開發原則
  - 保留未來擴展性
- **當前設計**:
  - User 只管理自己的屬性
  - 不持有 `List<ClothingItem>`（ClothingItem 是獨立聚合）
  - 不持有 UserPreference（當前階段尚未實作）
- **未來演進**:
```csharp
  // Phase 1（當前）：User 單純管理自己
  public class User
  {
      public Guid Id { get; private set; }
      public string LineUserId { get; private set; }
      // ...
  }
  
  // Phase 2（未來）：User 控制 UserPreference
  public class User
  {
      private UserPreference _preferences;
      
      public void UpdatePreferences(...)
      {
          // User 負責驗證和更新 UserPreference
      }
  }
```
- **影響**: 開發人員需理解 Aggregate Root 不是「大物件」，而是「控制聚合邊界」

---

## ADR-013: ClothingItem 與 User 的獨立聚合設計

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: 討論為什麼 ClothingItem 不屬於 User 聚合
- **決策**: ClothingItem 和 User 是兩個獨立的聚合，透過單向關聯（外鍵）連接
- **爭議點**:
  - 問題：「每個 ClothingItem 都是 User 獨有的，為什麼不是 User 的聚合物？」
  - 這是一個合理的質疑！
- **兩種設計方案對比**:

**方案 A：ClothingItem 屬於 User 聚合**
```csharp
  public class User  // Aggregate Root
  {
      private List<ClothingItem> _clothingItems;
      
      public void AddClothingItem(...) { }
  }
  
  優點：
  - 符合業務語言「使用者擁有衣物」
  - 強一致性（可以保證「衣櫃不超過 100 件」）
  - 刪除 User 自動刪除衣物
  
  缺點：
  - 效能問題（載入 User 時載入所有衣物）
  - 記憶體問題（User 物件很大）
  - 並發問題（修改不同衣物會鎖定 User）
```

**方案 B：獨立聚合（架構文件採用）✅**
```csharp
  public class User  // Aggregate Root
  {
      public Guid Id { get; private set; }
      // 沒有 _clothingItems 集合
  }
  
  public class ClothingItem  // 獨立 Aggregate Root
  {
      public Guid OwnerId { get; private set; }  // 外鍵
  }
  
  優點：
  - 效能好（User 物件輕量）
  - 靈活查詢（可以直接查「所有啟用的衣物」）
  - 並發友善（修改不同衣物不鎖定）
  
  缺點：
  - 弱一致性（「衣櫃上限」規則在 Application Layer）
  - 需要多次查詢
```

- **架構師選擇方案 B 的原因**（推測）:
  1. LINE Bot 可能有很多使用者，每個人有很多衣物（效能考量）
  2. 推薦系統需要頻繁查詢衣物（不想每次都載入整個 User）
  3. 未來可能有「共享衣櫃」、「衣物市集」等功能（獨立聚合更靈活）

- **設計原則**（Vaughn Vernon 的建議）:
  > "Design small aggregates"（設計小聚合）
  > 
  > 當不確定時，傾向於「獨立聚合」，因為：
  > - 效能更好
  > - 更容易擴展
  > - 並發問題更少

- **何時該合併成大聚合？**
  - 有**強不變性約束**（例如：銀行帳戶的借貸必須平衡）
  - 集合**很小**（< 10 筆）
  - **總是一起載入**

- **影響**: 
  - 開發人員需理解「單向關聯」設計
  - 查詢衣物需要透過 Repository

---

## ADR-014: User 時間戳記設計

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: User 需要追蹤生命週期
- **決策**: User 包含 CreatedAt 和 UpdatedAt 時間戳記，使用 UTC 時間
- **理由**:
  - **CreatedAt**: 追蹤使用者註冊時間
  - **UpdatedAt**: 追蹤最後修改時間
  - **UTC**: 避免時區問題（伺服器可能遷移到不同地區）
- **設計細節**:
```csharp
  // 建立時
  var now = DateTime.UtcNow;
  CreatedAt = now;
  UpdatedAt = now;  // 建立時相同
  
  // 更新時
  public void UpdateDisplayName(string newName)
  {
      DisplayName = newName;
      UpdatedAt = DateTime.UtcNow;  // 更新時間戳記
  }
```
- **為什麼用 UTC？**
  - ✅ 全球統一（不受伺服器時區影響）
  - ✅ 資料庫儲存一致
  - ✅ 前端顯示時再轉換成使用者時區
  - ❌ 避免用 DateTime.Now（會受伺服器時區影響）
- **測試策略**:
```csharp
  // 使用 BeCloseTo 處理執行時間誤差
  user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
```
- **影響**: 
  - 所有 Entity 的時間欄位都應使用 UTC
  - 測試需要考慮執行時間誤差

---

## ADR-015: User 外部識別碼設計

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: User 需要與 LINE 平台整合
- **決策**: User 同時擁有內部 ID（Guid）和外部 ID（LineUserId）
- **理由**:
  - **Id (Guid)**: 系統內部唯一識別（資料庫主鍵）
  - **LineUserId (string)**: LINE 平台識別（外部系統整合）
- **為什麼需要兩個 ID？**

| ID 類型 | 用途 | 範例 | 由誰產生 |
|---------|------|------|----------|
| **Id** | 系統內部使用 | `550e8400-e29b-...` | 系統產生 |
| **LineUserId** | 與 LINE 整合 | `U1234567890abcdef` | LINE 平台產生 |

- **實務場景**:
```csharp
  // LINE Webhook 事件
  {
    "events": [{
      "source": {
        "userId": "U1234567890"  // ← 這是 LineUserId
      }
    }]
  }
  
  // 我們的系統
  var user = await userRepository.GetByLineUserIdAsync("U1234567890");
  // 回傳：User { Id = 550e8400-..., LineUserId = "U1234567890" }
```
- **設計模式**: 這是「外部識別碼」模式（External Identity Pattern）
- **影響**: 
  - Repository 需要提供 `GetByLineUserIdAsync` 方法
  - LineUserId 應該有唯一索引（資料庫層面）

---

## ADR-016: Location 可選欄位設計

- **日期**: 2025-11-03
- **狀態**: 已採納（業務規則待確認）✨ NEW
- **背景**: 決定 Location 是否必填
- **決策**: Location 是可選欄位（可以為 null 或空白）
- **理由**（基於合理推測，待架構師確認）:
  - 使用者剛註冊時可能還沒設定位置
  - 使用者可以清除位置（隱私考量）
  - 與 DisplayName 不同（DisplayName 必須有值）
- **業務規則對比**:

| 欄位 | 必填？ | 理由 | 驗證 |
|------|--------|------|------|
| **LineUserId** | ✅ 是 | 無法識別使用者 | ✅ 驗證 |
| **DisplayName** | ✅ 是 | 無法顯示使用者 | ✅ 驗證 |
| **Location** | ❌ 否 | 可以稍後設定 | ❌ 不驗證 |

- **實作細節**:
```csharp
  public void UpdateLocation(string newLocation)
  {
      // 不驗證，允許 null 或空白
      Location = newLocation;
      UpdatedAt = DateTime.UtcNow;
  }
```
- **標記待確認**:
```csharp
  /// <summary>
  /// TODO: 向架構師確認 Location 是否可為 null
  /// 當前假設：可選（使用者可以稍後設定或清除）
  /// </summary>
  public string Location { get; private set; }
```
- **影響**: 
  - Application Layer 需要處理 Location 為 null 的情況
  - WeatherService 可能需要預設位置

---

## ADR-017: Theory 測試策略

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: 決定如何測試多個相似案例
- **決策**: 使用 `[Theory]` + `[InlineData]` 進行參數化測試
- **理由**:
  - 減少重複程式碼
  - 清楚顯示測試案例
  - 容易擴展
- **測試數量計算**:
```csharp
  // 這會產生 3 筆測試案例
  [Theory]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Create_InvalidLineUserId_ShouldThrowDomainException(...)
  
  // Test Explorer 顯示：
  // ✅ Create_InvalidLineUserId_ShouldThrowDomainException(invalidLineUserId: null)
  // ✅ Create_InvalidLineUserId_ShouldThrowDomainException(invalidLineUserId: "")
  // ✅ Create_InvalidLineUserId_ShouldThrowDomainException(invalidLineUserId: "   ")
```
- **User Entity 測試統計**:
  - 測試方法數：7 個
  - 實際測試案例：13 筆（Theory 展開）
  - 計算：1 + 3 + 3 + 1 + 3 + 1 + 1 = 13
- **何時使用 Theory**:
  - ✅ 測試相同邏輯的不同輸入（如：null, "", "   "）
  - ✅ 邊界值測試（如：-1, 0, 1）
  - ❌ 測試不同的業務邏輯（應該用不同的 Fact）
- **影響**: 測試報告會顯示每個參數值，方便除錯

---

## ADR-018: 業務規則文檔化策略

- **日期**: 2025-11-03
- **狀態**: 已採納 ✨ NEW
- **背景**: 討論如何處理不明確的業務規則
- **決策**: 合理推測 + 標記 TODO + 向架構師確認
- **問題來源**:
  - 架構文件的 ER Diagram 沒有定義欄位的驗證規則
  - DisplayName 是否必填？
  - Location 是否可為 null？
- **決策流程**:
```
  1. 發現需求不明確
     ↓
  2. 合理推測（基於常識和類似案例）
     ↓
  3. 在程式碼中標記 TODO
     ↓
  4. 向架構師/PO 確認
     ↓
  5. 更新文件和程式碼
```
- **程式碼標記範例**:
```csharp
  /// <summary>
  /// 建立新使用者
  /// 
  /// 業務規則（部分為合理假設，待架構師確認）：
  /// - LineUserId: 必填 ✓（來自 LINE API，確定必填）
  /// - DisplayName: 必填 ❓（假設：顯示需要，待確認）
  /// - Location: 可選 ❓（假設：可以晚點設定，待確認）
  /// 
  /// TODO: Issue #123 - 向架構師確認 DisplayName 驗證規則
  /// </summary>
  public static User Create(...)
```
- **理想的架構文件應該包含**:
```markdown
  ### DisplayName
  - **必填**：是  ← 明確說明
  - **長度**：1-50 字元
  - **允許字元**：任何 Unicode 字元
  - **錯誤碼**：INVALID_DISPLAY_NAME
```
- **影響**: 
  - 開發人員應質疑不明確的需求
  - 合理推測是務實的做法（但必須標記）
  - 架構師應該提供更完整的文件

---

## Domain Service 概念導入

### Domain Service vs Application Service

**何時使用 Domain Service**（三個條件）:
1. ✅ 邏輯不屬於單一 Entity（需要協調多個 Entity）
2. ✅ 邏輯屬於領域層（是業務邏輯，不是技術細節）
3. ✅ 無狀態（Stateless）（不需要記憶之前的操作）

**判斷流程**:
```
問題：「組合穿搭」的邏輯應該放哪裡？

Step 1: 是否屬於單一 Entity 的職責？
├─ 是 → 放在 Entity 內部
└─ 否 → 繼續

Step 2: 是否需要持久化狀態？
├─ 是 → 可能需要新的 Entity
└─ 否 → 繼續

Step 3: 是否屬於業務邏輯？
├─ 是 → Domain Service ✅
└─ 否 → Application Service 或 Infrastructure

結論：OutfitCoordinator 是 Domain Service
```

**Domain Service vs Application Service 對比**:

| 特性 | Domain Service | Application Service |
|------|----------------|---------------------|
| **位置** | Domain Layer | Application Layer |
| **職責** | 領域邏輯（業務規則） | 編排流程（協調） |
| **依賴** | 只依賴 Domain 物件 | 依賴 Repository、Domain Service |
| **範例** | OutfitCoordinator | GetRecommendationHandler |
| **狀態** | 無狀態 | 無狀態 |

**範例**:
```csharp
// ✅ Domain Service（領域邏輯）
public class OutfitCoordinator
{
    public Outfit CreateOutfit(
        IEnumerable<ClothingItem> items,  // ← 直接傳入 Domain 物件
        Weather weather,
        Occasion occasion)
    {
        // 業務規則：過濾、選擇、配色協調
    }
}

// ✅ Application Service（編排流程）
public class GetRecommendationHandler
{
    public async Task<RecommendationDto> Handle(...)
    {
        // 1. 從 Repository 取得資料
        var user = await _userRepo.GetByLineUserIdAsync(...);
        var items = await _clothingRepo.GetByOwnerIdAsync(...);
        var weather = await _weatherService.GetCurrentWeatherAsync(...);
        
        // 2. 呼叫 Domain Service（核心邏輯）
        var outfit = _coordinator.CreateOutfit(items, weather, occasion);
        
        // 3. 轉換成 DTO 回傳
        return RecommendationDto.FromDomain(outfit, weather);
    }
}
```

---

## 學習方法論

### 蘇格拉底式學習法

**傳統教學**（被動）:
```
老師：「這樣寫」
學生：「好的」
↓
學生不理解「為什麼」
```

**蘇格拉底式教學**（主動）:
```
老師：「為什麼這裡用 private set？」
學生：「因為... [思考] ...不允許外部直接修改」
老師：「對！那如果是 public set 會怎樣？」
學生：「[思考] ...可以繞過驗證」
↓
學生真正理解「為什麼」
```

**核心原則**:
- 透過提問引導思考
- 讓學生自己推導答案
- 鼓勵質疑和批判

### 批判性思考的重要性

**從初級到資深的關鍵**:
```
初級工程師：
「架構文件說要用工廠方法」→ 照做

資深工程師：
「為什麼要用工廠方法？」
「有沒有更好的方案？」
「這個決策的 trade-off 是什麼？」
→ 理解後決定是否照做
```

**本次課程的批判性思考範例**:
1. ✅ 質疑「為什麼 ClothingItem 不屬於 User 聚合」
2. ✅ 質疑「業務規則的來源」（文件沒寫）
3. ✅ 質疑「測試數量」（13 筆 vs 7 個）
4. ✅ 發現「直接給答案」的問題

**價值**:
- 避免盲從
- 深度理解
- 發現問題
- 持續改進

---

## 下一步計劃

### 下次課程目標（1 小時）

**實作 OutfitCoordinator Domain Service**

**包含**:
1. Weather Value Object（溫度 + 濕度）
2. Occasion Enum（場合）
3. Outfit Entity（穿搭組合）
4. **OutfitCoordinator Domain Service**（核心業務邏輯）

**學習重點**:
- Domain Service 的測試方式
- 如何封裝複雜的業務規則
- 私有方法的提取（重構）
- Strategy Pattern 的初步理解

**教學方式改進**:
- ✅ 學生先看測試，推導實作
- ✅ 老師提示方向，不直接給答案
- ✅ 經歷完整的 TDD 流程
- ✅ 每個設計決策都先討論