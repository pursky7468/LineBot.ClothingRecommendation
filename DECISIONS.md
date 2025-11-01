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

## ADR-007: Min = Max 允許（精確溫度）

- **日期**: 2025-11-01
- **狀態**: 已採納
- **決策**: `TemperatureRange.FromRange(25, 25)` 合法
- **理由**: 
  - 可以表達「只適合特定溫度」的需求
  - 更有彈性
  - 使用 `Min > Max` 而非 `Min >= Max` 驗證
- **範例**: 冰刀鞋只適合 0°C → `FromRange(0, 0)`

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

### 測試驗證策略

**穩定度優先級**：
1. ErrorCode（最穩定）
2. 例外類型
3. 業務邏輯結果
4. 訊息內容（最不穩定）

**避免測試**：
- 中文訊息（編碼問題）
- 日期格式（區域設定問題）
- 任何與 Culture 相關的內容