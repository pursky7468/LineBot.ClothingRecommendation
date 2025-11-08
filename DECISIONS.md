# 技術決策記錄（索引）

> 此檔案提供關鍵決策的快速索引和摘要
> 詳細討論請見: `DECISIONS-DETAILED.md`

---

## 🎯 關鍵決策速查

### ADR-001: 採用 Clean Architecture
- **狀態**: 已採納
- **摘要**: 業務邏輯獨立、可測試性高、未來可擴展
- **詳細**: `DECISIONS-DETAILED.md#ADR-001`

### ADR-002: 使用 Entity Framework Core
- **狀態**: 計劃中
- **摘要**: 團隊熟悉、支援 Migration、與 .NET 整合好
- **詳細**: `DECISIONS-DETAILED.md#ADR-002`

### ADR-003: Temperature 使用 int 而非 decimal
- **狀態**: 已採納
- **摘要**: 溫度推薦不需要小數精度，整數足夠且更簡單
- **詳細**: `DECISIONS-DETAILED.md#ADR-003`

### ADR-004: 使用 GitHub Actions
- **狀態**: 已採納
- **摘要**: 與 GitHub 整合、免費額度充足、設定簡單
- **詳細**: `DECISIONS-DETAILED.md#ADR-004`

### ADR-005: TemperatureRange 使用工廠方法
- **狀態**: 已採納
- **日期**: 2025-11-01
- **摘要**: 保持風格一致，未來可擴展（ForSummer, ForWinter）
- **詳細**: `DECISIONS-DETAILED.md#ADR-005`

### ADR-006: 測試使用 ErrorCode 而非中文訊息
- **狀態**: 已採納
- **日期**: 2025-11-01
- **摘要**: 跨平台無編碼問題，更穩定，精確驗證
- **詳細**: `DECISIONS-DETAILED.md#ADR-006`

### ADR-007: TemperatureRange 允許 Min = Max
- **狀態**: 已採納
- **日期**: 2025-11-01
- **摘要**: 表達「只適合特定溫度」，更有彈性
- **詳細**: `DECISIONS-DETAILED.md#ADR-007`

### ADR-008: ClothingItem 使用 Entity 模式
- **狀態**: 已採納
- **日期**: 2025-11-02
- **摘要**: 需要追蹤特定衣物，有生命週期，有狀態改變
- **詳細**: `DECISIONS-DETAILED.md#ADR-008`

### ADR-009: ClothingItem 組合 TemperatureRange
- **狀態**: 已採納
- **日期**: 2025-11-02
- **摘要**: 封裝邏輯，避免原始型別氾濫，提升可測試性
- **詳細**: `DECISIONS-DETAILED.md#ADR-009`

### ADR-010: Entity 測試策略
- **狀態**: 已採納
- **日期**: 2025-11-02
- **摘要**: 聚焦業務邏輯，最低 80% 覆蓋率，不測相等性
- **詳細**: `DECISIONS-DETAILED.md#ADR-010`

### ADR-011: 邊界值測試強制要求
- **狀態**: 已採納
- **日期**: 2025-11-02
- **摘要**: 所有範圍判斷必須包含邊界值測試
- **詳細**: `DECISIONS-DETAILED.md#ADR-011`

### ADR-012: User 作為 Aggregate Root ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: 當前階段只管理自己，未來可能控制 UserPreference
- **詳細**: `DECISIONS-DETAILED.md#ADR-012`

### ADR-013: ClothingItem 與 User 的獨立聚合設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: 單向關聯（ClothingItem.OwnerId → User.Id），效能考量
- **詳細**: `DECISIONS-DETAILED.md#ADR-013`

### ADR-014: User 時間戳記設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: CreatedAt + UpdatedAt，使用 UTC 避免時區問題
- **詳細**: `DECISIONS-DETAILED.md#ADR-014`

### ADR-015: User 外部識別碼設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: Id（內部）+ LineUserId（外部整合）
- **詳細**: `DECISIONS-DETAILED.md#ADR-015`

### ADR-016: Location 可選欄位設計 ✨ NEW
- **狀態**: 已採納（業務規則待確認）
- **日期**: 2025-11-03
- **摘要**: Location 可為 null，使用者可稍後設定或清除
- **詳細**: `DECISIONS-DETAILED.md#ADR-016`

### ADR-017: Theory 測試策略 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: 使用 [Theory] + [InlineData] 進行參數化測試
- **詳細**: `DECISIONS-DETAILED.md#ADR-017`

### ADR-018: 業務規則文檔化策略 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-03
- **摘要**: 合理推測 + 標記 TODO + 向架構師確認
- **詳細**: `DECISIONS-DETAILED.md#ADR-018`

### ADR-019: OutfitCoordinator 作為 Domain Service ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 穿搭推薦邏輯跨越多個 Entity，使用 Domain Service 封裝
- **詳細**: `DECISIONS-DETAILED.md#ADR-019`

### ADR-020: OutfitCoordinator MVP 實作策略 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 先實作基本功能（溫度過濾+選擇），配色和場合過濾留待未來
- **詳細**: `DECISIONS-DETAILED.md#ADR-020`

### ADR-021: Color Value Object 設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 使用十六進位格式（#RRGGBB），正則表達式驗證，預定義常用顏色
- **詳細**: `DECISIONS-DETAILED.md#ADR-021`

### ADR-022: Outfit Entity 設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 穿搭組合作為 Entity，驗證類別正確性（Top/Bottom）
- **詳細**: `DECISIONS-DETAILED.md#ADR-022`

### ADR-023: ClothingItem 升級使用 Color VO ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 從 string PrimaryColor 升級為 Color VO，避免原始型別氾濫
- **詳細**: `DECISIONS-DETAILED.md#ADR-023`

### ADR-024: Weather Value Object 組合設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: Weather 組合 Temperature，未來可擴展（濕度、降雨機率）
- **詳細**: `DECISIONS-DETAILED.md#ADR-024`

---

## 📋 測試策略

- **Domain Layer**: 100% 覆蓋率（強制）
- **Application Layer**: 80%+
- **Infrastructure Layer**: 60%+
- **工具**: xUnit + FluentAssertions + Fine Code Coverage

---

## 📝 命名規範

- **檔案**: 英文 PascalCase
- **Commit**: `<type>: <description>`
  - feat: 新功能
  - fix: 修正
  - docs: 文檔
  - test: 測試
  - refactor: 重構

---

## 🔗 相關文件

- **詳細決策**: `DECISIONS-DETAILED.md`
- **當前進度**: `PROGRESS.md`
- **完整歷史**: `PROGRESS-HISTORY.md`
- **快速啟動**: `QUICK-START.md`

---

**最後更新**: 2025-11-06
### ADR-025: ValueObject GetHashCode 使用標準算法 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 使用 hash * 31 + value 代替 XOR，避免碰撞
- **詳細**: `DECISIONS-DETAILED.md#ADR-025`

---

## 🏗️ Application Layer 決策

### ADR-026: Application Layer 依賴反轉原則 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: Application Layer 定義 Interfaces（Ports），Infrastructure Layer 實作
- **詳細**: `DECISIONS-DETAILED.md#ADR-026`

### ADR-027: 使用 MediatR 實作 CQRS 模式 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: Command/Query 解耦，使用 IRequest/IRequestHandler 模式
- **詳細**: `DECISIONS-DETAILED.md#ADR-027`

### ADR-028: DTO 轉換使用 FromDomain 靜態工廠方法 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 封裝轉換邏輯，避免在 Handler 中散落轉換程式碼
- **詳細**: `DECISIONS-DETAILED.md#ADR-028`

### ADR-029: Handler 只負責編排，不含業務邏輯 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 業務規則在 Domain Layer，Handler 只編排流程
- **詳細**: `DECISIONS-DETAILED.md#ADR-029`

### ADR-030: FluentValidation + ValidationBehavior 自動驗證 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: MediatR Pipeline 自動驗證，避免重複驗證程式碼
- **詳細**: `DECISIONS-DETAILED.md#ADR-030`

### ADR-031: Repository Interface 設計原則 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: 回傳 Domain Entity，使用 async/await，包含 CancellationToken
- **詳細**: `DECISIONS-DETAILED.md#ADR-031`

### ADR-032: IWeatherService location 參數使用 string ✨ NEW
- **狀態**: 已採納（技術債）
- **日期**: 2025-11-06
- **摘要**: MVP 階段使用 string，未來應改為 Location Value Object
- **詳細**: `DECISIONS-DETAILED.md#ADR-032`

### ADR-033: GetRecommendation 使用預設值策略 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: Occasion 預設 Casual，Location 預設 Taipei
- **詳細**: `DECISIONS-DETAILED.md#ADR-033`

### ADR-034: Application Layer 例外設計 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-06
- **摘要**: ApplicationException 與 DomainException 分離，UserNotFoundException 包含 LineUserId
- **詳細**: `DECISIONS-DETAILED.md#ADR-034`

---

## 🏗️ Infrastructure Layer 決策

### ADR-035: EF Core Owned Entity 處理複雜 Value Object ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-07
- **摘要**: TemperatureRange 使用 OwnsOne，映射為多個資料庫欄位
- **詳細**: `DECISIONS-DETAILED.md#ADR-035`

### ADR-036: EF Core Value Conversion 處理簡單 Value Object ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-07
- **摘要**: Color 使用 HasConversion，儲存為 HexCode 字串
- **詳細**: `DECISIONS-DETAILED.md#ADR-036`

### ADR-037: Repository 查詢使用 AsNoTracking ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-07
- **摘要**: 所有讀取操作使用 AsNoTracking 提升效能
- **詳細**: `DECISIONS-DETAILED.md#ADR-037`

### ADR-038: 開發環境使用 InMemory Database ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-07
- **摘要**: 無連線字串時自動切換到 InMemory Database
- **詳細**: `DECISIONS-DETAILED.md#ADR-038`

### ADR-039: ClothingItem 新增 OwnerId 支援使用者範圍查詢 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-07
- **摘要**: Domain Entity 新增 OwnerId 屬性，支援 Repository 使用者範圍查詢
- **詳細**: `DECISIONS-DETAILED.md#ADR-039`

---

## 🎨 Presentation Layer 決策

### ADR-040: 使用 LineBotSDK 而非官方 SDK ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-08
- **摘要**: 選擇 isRock.LineBot (LineBotSDK 2.18.40) 支援完整功能且更新活躍
- **詳細**: `DECISIONS-DETAILED.md#ADR-040`

### ADR-041: Controller-based 而非 Minimal API ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-08
- **摘要**: 使用傳統 Controller Pattern 提供更清晰的結構和測試性
- **詳細**: `DECISIONS-DETAILED.md#ADR-041`

### ADR-042: Extension Method Pattern 進行 DI 註冊 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-08
- **摘要**: 每層提供 AddXxx() 擴展方法，Program.cs 保持簡潔
- **詳細**: `DECISIONS-DETAILED.md#ADR-042`

### ADR-043: LINE Bot SDK Singleton 生命週期 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-08
- **摘要**: Bot 實例註冊為 Singleton，無狀態且減少實例建立開銷
- **詳細**: `DECISIONS-DETAILED.md#ADR-043`

### ADR-044: Swagger 僅啟用於開發環境 ✨ NEW
- **狀態**: 已採納
- **日期**: 2025-11-08
- **摘要**: Swagger UI 只在 Development 環境啟用，避免生產環境暴露 API 資訊
- **詳細**: `DECISIONS-DETAILED.md#ADR-044`

---

**最後更新**: 2025-11-08
