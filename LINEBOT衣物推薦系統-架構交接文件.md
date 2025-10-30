## 架構師交接文件包（Technical Handover Package）

### **文件清單總覽**

```
📦 LINEBOT 衣物推薦系統 - 架構交接包
│
├── 📄 01_架構決策記錄 (ADR - Architecture Decision Records)
├── 📄 02_系統架構文件 (System Architecture Document)
├── 📄 03_領域模型設計 (Domain Model Design)
├── 📄 04_API 規格文件 (API Specification)
├── 📄 05_資料庫設計文件 (Database Schema)
├── 📄 06_開發規範與準則 (Development Guidelines)
├── 📄 07_專案結構範本 (Project Template)
├── 📄 08_測試策略文件 (Testing Strategy)
├── 📄 09_部署架構文件 (Deployment Architecture)
└── 📄 10_開發路線圖 (Development Roadmap)
```

---

## 📄 文件 01：架構決策記錄 (ADR)

### **目的**：記錄「為什麼」做這些決定，而不只是「做了什麼」

```markdown
# ADR-001: 採用 Clean Architecture

## 狀態
已採納 (Accepted) | 2025-10-28

## 背景與問題
LINEBOT 衣物推薦系統需要：
1. 高可測試性（TDD 開發）
2. 業務邏輯與技術實作分離
3. 未來可能從 LINE 擴展到其他平台（如 Discord、Telegram）
4. 團隊成員對 SOLID 原則有共識

## 決策
採用 Clean Architecture 四層結構：
- Domain Layer（領域層）
- Application Layer（應用層）
- Infrastructure Layer（基礎設施層）
- Presentation Layer（呈現層）

## 理由
✅ 優點：
- 業務邏輯完全獨立，可直接單元測試
- 符合 DIP（依賴反轉原則）
- 易於切換實作（如從 SQL Server 換到 PostgreSQL）
- 符合團隊技術棧（C# + .NET）

❌ 缺點：
- 初期需要更多的檔案和介面
- 學習曲線較陡峭
- 小型專案可能過度設計

## 替代方案
1. **傳統三層架構**：被否決，因為業務邏輯容易散落
2. **CQRS + Event Sourcing**：被否決，對此專案過於複雜

## 影響
- 開發人員需要理解 Clean Architecture 原則
- Code Review 需檢查依賴方向是否正確
- 預估初期開發速度降低 20%，但長期維護成本降低 40%

## 相關文件
- [Clean Architecture 官方書籍](https://www.amazon.com/Clean-Architecture-Craftsmans-Software-Structure/dp/0134494164)
- 內部培訓簡報：`docs/training/clean-architecture-101.pptx`
```

---

```markdown
# ADR-002: 選擇 Entity Framework Core 作為 ORM

## 狀態
已採納 (Accepted) | 2025-10-28

## 背景與問題
需要一個 ORM 工具來處理資料持久化。

## 決策
使用 Entity Framework Core 8.0，採用 Code-First 方式。

## 理由
✅ 優點：
- 團隊熟悉度高
- 支援 Migration（版本控制友善）
- 與 .NET 生態系整合良好
- 支援 LINQ 查詢

❌ 缺點：
- 效能不如 Dapper（但此專案流量不大）
- 產生的 SQL 較複雜

## 替代方案
1. **Dapper**：被否決，需要手寫 SQL，維護成本高
2. **ADO.NET**：被否決，過於底層

## 實作注意事項
- Repository 不可直接暴露 `IQueryable`（防止洩漏 EF 抽象）
- 使用 Specification Pattern 封裝複雜查詢
- 在 Repository 實作中使用 `.AsNoTracking()` 提升讀取效能
```

---

```markdown
# ADR-003: 推薦引擎採用規則引擎（Rule Engine）

## 狀態
已採納 (Accepted) | 2025-10-28

## 背景與問題
需要決定推薦邏輯的實作方式。

## 決策
MVP 階段使用「規則引擎」（Rule-Based System），而非機器學習。

## 理由
✅ 優點：
- 邏輯透明，可解釋性高
- 無需訓練資料
- 開發速度快
- 易於調整規則

❌ 缺點：
- 推薦精準度不如 ML 模型
- 規則複雜時難以維護

## 未來演進路徑
Phase 1: 規則引擎（當前）
Phase 2: 混合模式（規則 + 協同過濾）
Phase 3: 深度學習模型

## 技術選型
使用 Strategy Pattern 設計，確保未來可無痛替換為 ML 模型。

```

---

## 📄 文件 02：系統架構文件

### **2.1 系統全景圖（Context Diagram）**

```mermaid
graph TB
    User[LINE 使用者] -->|傳送訊息| LINE[LINE Platform]
    LINE -->|Webhook| API[LINEBOT API]
    API -->|查詢天氣| Weather[OpenWeather API]
    API -->|讀寫資料| DB[(PostgreSQL)]
    API -->|回傳推薦| LINE
    LINE -->|顯示結果| User
    
    Admin[系統管理員] -->|管理衣物庫| AdminPanel[管理後台]
    AdminPanel -->|CRUD| DB
```

---

### **2.2 Clean Architecture 層次圖**

```mermaid
graph TB
    subgraph Presentation["Presentation Layer"]
        Controller[LineWebhookController]
        Middleware[ExceptionHandlingMiddleware]
    end
    
    subgraph Infrastructure["Infrastructure Layer"]
        Repo[UserRepository]
        WeatherSvc[ExternalWeatherService]
        DBContext[ApplicationDbContext]
    end
    
    subgraph Application["Application Layer"]
        Handler[GetRecommendationHandler]
        IUserRepo[IUserRepository Interface]
        IWeatherSvc[IWeatherService Interface]
        DTO[RecommendationDto]
    end
    
    subgraph Domain["Domain Layer"]
        Entity[ClothingItem Entity]
        ValueObj[Temperature ValueObject]
        DomainSvc[OutfitCoordinator]
    end
    
    Controller -->|發送 Command| Handler
    Handler -->|呼叫| IUserRepo
    Handler -->|呼叫| IWeatherSvc
    Handler -->|使用| DomainSvc
    
    Repo -.實作.-> IUserRepo
    WeatherSvc -.實作.-> IWeatherSvc
    
    DomainSvc -->|操作| Entity
    DomainSvc -->|使用| ValueObj
    
    style Domain fill:#fff4e6
    style Application fill:#e3f2fd
    style Infrastructure fill:#f3e5f5
    style Presentation fill:#e8f5e9
```

---

### **2.3 關鍵設計模式**

| 模式 | 應用位置 | 目的 |
|------|---------|------|
| **Repository Pattern** | Infrastructure | 抽象化資料存取 |
| **Strategy Pattern** | Domain | 推薦演算法可抽換 |
| **CQRS (簡化版)** | Application | 讀寫分離 |
| **Factory Pattern** | Domain | 複雜實體創建 |
| **Unit of Work** | Infrastructure | 交易管理 |
| **Mediator Pattern** | Application | 解耦 Controller 與 Handler |

---

## 📄 文件 03：領域模型設計

### **3.1 核心領域實體（Entities）**

```csharp
/// <summary>
/// 領域實體：衣物品項
/// 架構師說明：
/// - 這是聚合根（Aggregate Root）
/// - 所有對 ClothingItem 的修改必須透過其公開方法
/// - 使用私有 setter 確保封裝性
/// </summary>
public class ClothingItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ClothingCategory Category { get; private set; }
    public TemperatureRange SuitableTemperature { get; private set; }
    public Color PrimaryColor { get; private set; }
    public bool IsActive { get; private set; }
    
    // 私有建構函數：防止外部直接 new
    private ClothingItem() { }
    
    // 工廠方法：唯一的創建入口
    public static ClothingItem Create(
        string name,
        ClothingCategory category,
        TemperatureRange suitableTemperature,
        Color primaryColor)
    {
        // 業務規則驗證
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("衣物名稱不可為空");
        
        return new ClothingItem
        {
            Id = Guid.NewGuid(),
            Name = name,
            Category = category,
            SuitableTemperature = suitableTemperature,
            PrimaryColor = primaryColor,
            IsActive = true
        };
    }
    
    // 業務邏輯：判斷是否適合當前溫度
    public bool IsSuitableFor(Temperature currentTemp)
    {
        return IsActive && SuitableTemperature.Contains(currentTemp);
    }
    
    // 業務邏輯：停用衣物
    public void Deactivate()
    {
        IsActive = false;
    }
}
```

---

### **3.2 值物件（Value Objects）**

```csharp
/// <summary>
/// 值物件：溫度
/// 架構師說明：
/// - 值物件是不可變的（Immutable）
/// - 相等性基於值而非引用
/// - 無 ID，無生命週期
/// </summary>
public class Temperature : ValueObject
{
    public int Celsius { get; }
    
    private Temperature(int celsius)
    {
        if (celsius < -273)
            throw new DomainException("溫度不可低於絕對零度");
        
        Celsius = celsius;
    }
    
    // 工廠方法：提供語意化的創建方式
    public static Temperature FromCelsius(int celsius) => new(celsius);
    public static Temperature FromKelvin(double kelvin) => new((int)(kelvin - 273.15));
    public static Temperature FromFahrenheit(double fahrenheit) 
        => new((int)((fahrenheit - 32) * 5 / 9));
    
    // 值物件相等性比較（重寫 GetEqualityComponents）
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Celsius;
    }
    
    // 提供領域語言
    public bool IsHot() => Celsius > 30;
    public bool IsCold() => Celsius < 10;
}
```

---

### **3.3 領域服務（Domain Services）**

```csharp
/// <summary>
/// 領域服務：穿搭協調器
/// 架構師說明：
/// - 當業務邏輯不屬於單一實體時，使用領域服務
/// - 這裡封裝「組合穿搭」的複雜規則
/// - 無狀態（Stateless），可註冊為 Singleton
/// </summary>
public class OutfitCoordinator
{
    // 核心業務邏輯：根據條件組合穿搭
    public Outfit CreateOutfit(
        IEnumerable<ClothingItem> availableItems,
        Weather weather,
        Occasion occasion)
    {
        // 步驟 1：過濾適合溫度的衣物
        var suitableItems = availableItems
            .Where(item => item.IsSuitableFor(weather.Temperature))
            .ToList();
        
        if (!suitableItems.Any())
            throw new DomainException("目前沒有適合的衣物");
        
        // 步驟 2：根據場合過濾
        var appropriateItems = FilterByOccasion(suitableItems, occasion);
        
        // 步驟 3：選擇上衣
        var top = SelectTop(appropriateItems);
        
        // 步驟 4：選擇下著（需配色協調）
        var bottom = SelectBottomCompatibleWith(appropriateItems, top);
        
        return Outfit.Create(top, bottom, weather, occasion);
    }
    
    // 私有方法：封裝業務規則
    private IEnumerable<ClothingItem> FilterByOccasion(
        IEnumerable<ClothingItem> items,
        Occasion occasion)
    {
        // 業務規則：正式場合需要特定類別
        if (occasion == Occasion.Formal)
        {
            return items.Where(i => 
                i.Category == ClothingCategory.Shirt ||
                i.Category == ClothingCategory.Blazer ||
                i.Category == ClothingCategory.DressPants);
        }
        
        return items;
    }
    
    private ClothingItem SelectTop(IEnumerable<ClothingItem> items)
    {
        // 業務規則：優先選擇襯衫或 T 恤
        return items
            .Where(i => i.Category.IsTop())
            .OrderByDescending(i => i.Category == ClothingCategory.Shirt)
            .FirstOrDefault()
            ?? throw new DomainException("沒有可用的上衣");
    }
    
    private ClothingItem SelectBottomCompatibleWith(
        IEnumerable<ClothingItem> items,
        ClothingItem top)
    {
        // 業務規則：配色協調
        return items
            .Where(i => i.Category.IsBottom())
            .Where(i => ColorMatchingRules.AreCompatible(i.PrimaryColor, top.PrimaryColor))
            .FirstOrDefault()
            ?? throw new DomainException("沒有可搭配的下著");
    }
}
```

---

## 📄 文件 04：API 規格文件

### **4.1 LINE Webhook 端點**

```yaml
# OpenAPI 3.0 規格

openapi: 3.0.0
info:
  title: LINEBOT 衣物推薦系統 API
  version: 1.0.0
  description: |
    架構師備註：
    - 所有 API 回應遵循 RFC 7807 (Problem Details)
    - 使用 MediatR 實作 CQRS 模式
    - Controller 僅負責 HTTP 關注點，業務邏輯在 Handler

servers:
  - url: https://api.clothing-bot.example.com
    description: Production
  - url: https://api-dev.clothing-bot.example.com
    description: Development

paths:
  /api/line/webhook:
    post:
      summary: LINE Webhook 接收端點
      description: |
        接收來自 LINE Platform 的事件
        架構師提醒：
        1. 必須在 3 秒內回應 200 OK
        2. 實際處理邏輯應使用背景工作
        3. 需驗證 X-Line-Signature 標頭
      security:
        - LineSignature: []
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/LineWebhookRequest'
      responses:
        '200':
          description: 成功接收
        '401':
          description: 簽章驗證失敗
        '500':
          description: 伺服器錯誤

components:
  securitySchemes:
    LineSignature:
      type: apiKey
      in: header
      name: X-Line-Signature
      description: LINE Platform 的 HMAC-SHA256 簽章

  schemas:
    LineWebhookRequest:
      type: object
      required:
        - events
      properties:
        events:
          type: array
          items:
            $ref: '#/components/schemas/LineEvent'
    
    LineEvent:
      type: object
      required:
        - type
        - source
      properties:
        type:
          type: string
          enum: [message, follow, unfollow]
        source:
          $ref: '#/components/schemas/LineSource'
        message:
          $ref: '#/components/schemas/LineMessage'
```

---

### **4.2 內部 Use Case 介面**

```csharp
/// <summary>
/// Use Case：取得穿搭推薦
/// 架構師說明：
/// - 這是 Application Layer 的核心使用案例
/// - 使用 MediatR 的 IRequest 介面
/// - Command 攜帶所有必要參數
/// </summary>
public class GetRecommendationCommand : IRequest<RecommendationDto>
{
    public string LineUserId { get; set; }
    public Occasion? RequestedOccasion { get; set; }  // 可選，若為 null 則使用預設值
    
    public GetRecommendationCommand(string lineUserId, Occasion? occasion = null)
    {
        if (string.IsNullOrWhiteSpace(lineUserId))
            throw new ArgumentException("LineUserId 不可為空", nameof(lineUserId));
        
        LineUserId = lineUserId;
        RequestedOccasion = occasion;
    }
}

/// <summary>
/// DTO：推薦結果
/// 架構師說明：
/// - DTO 只包含呈現層需要的資料
/// - 與 Domain Entity 不同，可包含計算欄位
/// - 使用靜態工廠方法從 Domain 轉換
/// </summary>
public class RecommendationDto
{
    public string TopItemName { get; set; }
    public string TopItemImageUrl { get; set; }
    public string BottomItemName { get; set; }
    public string BottomItemImageUrl { get; set; }
    public string ReasonText { get; set; }
    public int CurrentTemperature { get; set; }
    
    // 從 Domain 物件轉換
    public static RecommendationDto FromDomain(Outfit outfit, Weather weather)
    {
        return new RecommendationDto
        {
            TopItemName = outfit.Top.Name,
            TopItemImageUrl = outfit.Top.ImageUrl?.ToString(),
            BottomItemName = outfit.Bottom.Name,
            BottomItemImageUrl = outfit.Bottom.ImageUrl?.ToString(),
            ReasonText = GenerateReasonText(outfit, weather),
            CurrentTemperature = weather.Temperature.Celsius
        };
    }
    
    private static string GenerateReasonText(Outfit outfit, Weather weather)
    {
        return $"今天 {weather.Temperature.Celsius}°C，" +
               $"建議穿{outfit.Top.Name}搭配{outfit.Bottom.Name}，" +
               $"適合{outfit.Occasion.GetDisplayName()}場合。";
    }
}
```

---

## 📄 文件 05：資料庫設計文件

### **5.1 ER Diagram**

```mermaid
erDiagram
    User ||--o{ ClothingItem : owns
    User ||--|| UserPreference : has
    User ||--o{ RecommendationHistory : generates
    RecommendationHistory }o--|| Outfit : contains
    Outfit ||--|| ClothingItem : top
    Outfit ||--|| ClothingItem : bottom
    
    User {
        uuid Id PK
        string LineUserId UK
        string DisplayName
        string Location
        datetime CreatedAt
        datetime UpdatedAt
    }
    
    UserPreference {
        uuid Id PK
        uuid UserId FK
        string PreferredColors
        int PreferredOccasion
        bool IncludeAccessories
    }
    
    ClothingItem {
        uuid Id PK
        uuid OwnerId FK
        string Name
        int Category
        int MinTemperature
        int MaxTemperature
        string PrimaryColorHex
        string ImageUrl
        bool IsActive
    }
    
    Outfit {
        uuid Id PK
        uuid TopItemId FK
        uuid BottomItemId FK
        int Occasion
        int Temperature
    }
    
    RecommendationHistory {
        uuid Id PK
        uuid UserId FK
        uuid OutfitId FK
        datetime RecommendedAt
        bool WasAccepted
    }
```

---

### **5.2 EF Core 配置範例**

```csharp
/// <summary>
/// EF Core Entity Configuration
/// 架構師說明：
/// - 使用 Fluent API 而非 Data Annotations
/// - 將配置與 Domain Entity 分離（保持 Domain 純淨）
/// - 這個類別屬於 Infrastructure Layer
/// </summary>
public class ClothingItemConfiguration : IEntityTypeConfiguration<ClothingItem>
{
    public void Configure(EntityTypeBuilder<ClothingItem> builder)
    {
        // 資料表名稱
        builder.ToTable("ClothingItems");
        
        // 主鍵
        builder.HasKey(e => e.Id);
        
        // 屬性配置
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(e => e.Category)
            .IsRequired()
            .HasConversion<int>();  // Enum 儲存為 int
        
        // 值物件配置：將 TemperatureRange 展開到資料表
        builder.OwnsOne(e => e.SuitableTemperature, temp =>
        {
            temp.Property(t => t.MinCelsius)
                .HasColumnName("MinTemperature")
                .IsRequired();
            
            temp.Property(t => t.MaxCelsius)
                .HasColumnName("MaxTemperature")
                .IsRequired();
        });
        
        // 值物件配置：Color
        builder.OwnsOne(e => e.PrimaryColor, color =>
        {
            color.Property(c => c.HexCode)
                .HasColumnName("PrimaryColorHex")
                .HasMaxLength(7)
                .IsRequired();
        });
        
        // 索引
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => new { e.Category, e.IsActive });
        
        // 查詢過濾器：預設只查詢啟用的衣物
        builder.HasQueryFilter(e => e.IsActive);
    }
}
```

---

## 📄 文件 06：開發規範與準則

### **6.1 命名規範**

```csharp
// ✅ 正確範例

// 領域實體：使用名詞，單數形式
public class ClothingItem { }
public class User { }

// 值物件：使用名詞，描述性名稱
public class TemperatureRange { }
public class EmailAddress { }

// 領域服務：使用動詞+名詞組合
public class OutfitCoordinator { }
public class PriceCalculator { }

// Use Case Handler：使用動詞開頭
public class GetRecommendationHandler { }
public class CreateUserHandler { }

// Repository 介面：使用 I + Entity + Repository
public interface IUserRepository { }
public interface IClothingRepository { }

// DTO：使用名詞 + Dto 後綴
public class RecommendationDto { }
public class UserProfileDto { }

// Command/Query：使用動詞 + 名詞 + Command/Query
public class GetRecommendationCommand { }
public class UpdateUserPreferenceCommand { }
public class GetUserProfileQuery { }
```

---

### **6.2 Coding Guidelines**

```csharp
/// <summary>
/// 架構師規範：Domain Entity 範本
/// 
/// 必須遵循：
/// 1. 私有建構函數 + 工廠方法
/// 2. 私有 setter（封裝）
/// 3. 業務邏輯方法返回 void 或 Entity（不返回原始型別）
/// 4. 驗證邏輯放在 Entity 內部
/// 5. 使用領域語言命名方法
/// </summary>
public class [EntityName]
{
    // ✅ 屬性：私有 setter
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    
    // ✅ 私有建構函數
    private [EntityName]() { }
    
    // ✅ 工廠方法：唯一的創建入口
    public static [EntityName] Create(...)
    {
        // 業務規則驗證
        ValidateBusinessRules(...);
        
        return new [EntityName]
        {
            Id = Guid.NewGuid(),
            // ...
        };
    }
    
    // ✅ 業務邏輯：使用領域語言
    public void DoSomethingMeaningful()
    {
        // 修改狀態前先驗證
        EnsureInvariant();
        
        // 執行業務邏輯
        // ...
        
        // 可選：發布領域事件
        AddDomainEvent(new SomethingHappenedEvent(this));
    }
    
    // ✅ 私有驗證方法
    private static void ValidateBusinessRules(...)
    {
        if (...)
            throw new DomainException("違反業務規則");
    }
    
    private void EnsureInvariant()
    {
        // 確保不變性約束
    }
}
```

---

### **6.3 錯誤處理策略**

```csharp
/// <summary>
/// 架構師規範：自定義例外層次
/// 
/// Domain Layer → DomainException（業務規則違反）
/// Application Layer → ApplicationException（使用案例錯誤）
/// Infrastructure Layer → InfrastructureException（技術錯誤）
/// </summary>

// Domain Layer
public class DomainException : Exception
{
    public string ErrorCode { get; }
    
    public DomainException(string message, string errorCode = null) 
        : base(message)
    {
        ErrorCode = errorCode;
    }
}

// 具體業務例外
public class InvalidTemperatureException : DomainException
{
    public InvalidTemperatureException(int celsius)
        : base($"溫度 {celsius}°C 無效", "INVALID_TEMPERATURE")
    {
    }
}

// Application Layer
public class ApplicationException : Exception
{
    public ApplicationException(string message, Exception innerException = null)
        : base(message, innerException)
    {
    }
}

public class UserNotFoundException : ApplicationException
{
    public Guid UserId { get; }
    
    public UserNotFoundException(Guid userId)
        : base($"找不到使用者：{userId}")
    {
        UserId = userId;
    }
}

// Presentation Layer：全域例外處理
public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            DomainException domainEx => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "業務規則違反",
                Detail = domainEx.Message,
                Extensions = { ["errorCode"] = domainEx.ErrorCode }
            },
            
            UserNotFoundException notFoundEx => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "找不到資源",
                Detail = notFoundEx.Message
            },
            
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "系統錯誤",
                Detail = "請稍後再試"
            }
        };
        
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
```

---

## 📄 文件 07：專案結構範本

```bash
# 架構師提供的專案骨架
# 開發人員可以直接 clone 此結構開始開發

LineBot.ClothingRecommendation/
│
├── src/
│   │
│   ├── Domain/
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── ClothingItem.cs
│   │   │   └── Outfit.cs
│   │   ├── ValueObjects/
│   │   │   ├── Temperature.cs
│   │   │   ├── TemperatureRange.cs
│   │   │   └── Color.cs
│   │   ├── Enums/
│   │   │   ├── ClothingCategory.cs
│   │   │   └── Occasion.cs
│   │   ├── DomainServices/
│   │   │   └── OutfitCoordinator.cs
│   │   ├── Interfaces/  (Domain 定義的抽象)
│   │   │   └── IPricingService.cs
│   │   ├── Exceptions/
│   │   │   └── DomainException.cs
│   │   └── Common/
│   │       ├── Entity.cs  (基礎抽象類別)
│   │       └── ValueObject.cs
│   │
│   ├── Application/
│   │   ├── UseCases/
│   │   │   ├── GetRecommendation/
│   │   │   │   ├── GetRecommendationCommand.cs
│   │   │   │   ├── GetRecommendationHandler.cs
│   │   │   │   └── GetRecommendationValidator.cs  (FluentValidation)
│   │   │   └── UpdateUserPreference/
│   │   │       ├── UpdateUserPreferenceCommand.cs
│   │   │       └── UpdateUserPreferenceHandler.cs
│   │   ├── Interfaces/  (Application 定義的 Ports)
│   │   │   ├── IUserRepository.cs
│   │   │   ├── IClothingRepository.cs
│   │   │   └── IWeatherService.cs
│   │   ├── DTOs/
│   │   │   ├── RecommendationDto.cs
│   │   │   └── UserProfileDto.cs
│   │   ├── Common/
│   │   │   ├── Interfaces/
│   │   │   │   └── IUnitOfWork.cs
│   │   │   └── Behaviors/  (MediatR Pipeline Behaviors)
│   │   │       ├── ValidationBehavior.cs
│   │   │       └── LoggingBehavior.cs
│   │   └── Exceptions/
│   │       └── ApplicationException.cs
│   │
│   ├── Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/  (EF Core Fluent API)
│   │   │   │   ├── UserConfiguration.cs
│   │   │   │   └── ClothingItemConfiguration.cs
│   │   │   ├── Repositories/
│   │   │   │   ├── UserRepository.cs
│   │   │   │   └── ClothingRepository.cs
│   │   │   ├── UnitOfWork.cs
│   │   │   └── Migrations/  (EF Core Migrations)
│   │   ├── ExternalServices/
│   │   │   ├── LineMessagingService.cs
│   │   │   └── OpenWeatherMapService.cs
│   │   └── DependencyInjection.cs  (註冊 Infrastructure 服務)
│   │
│   └── WebApi/
│       ├── Controllers/
│       │   └── LineWebhookController.cs
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── appsettings.Production.json
│
├── tests/
│   ├── Domain.Tests/
│   │   ├── Entities/
│   │   │   └── ClothingItemTests.cs
│   │   ├── DomainServices/
│   │   │   └── OutfitCoordinatorTests.cs
│   │   └── ValueObjects/
│   │       └── TemperatureTests.cs
│   ├── Application.Tests/
│   │   └── UseCases/
│   │       └── GetRecommendationHandlerTests.cs
│   └── WebApi.IntegrationTests/
│       └── Controllers/
│           └── LineWebhookControllerTests.cs
│
├── docs/
│   ├── architecture/
│   │   ├── ADR-001-clean-architecture.md
│   │   └── system-context-diagram.png
│   ├── api/
│   │   └── openapi.yaml
│   └── database/
│       └── schema-diagram.png
│
├── .editorconfig  (統一編碼風格)
├── Directory.Build.props  (共用專案設定)
└── README.md
```

---

## 📄 文件 08：測試策略文件

### **8.1 測試金字塔**

```
        ┌─────────────┐
        │  E2E Tests  │  ← 少量（5%）
        │   (Slow)    │
        ├─────────────┤
        │ Integration │  ← 中量（15%）
        │    Tests    │
        ├─────────────┤
        │    Unit     │  ← 大量（80%）
        │    Tests    │
        └─────────────┘
```

### **8.2 測試範例**

```csharp
/// <summary>
/// 架構師範例：Domain Layer 單元測試
/// 特點：
/// - 無 Mock（Domain 無外部依賴）
/// - 測試業務邏輯
/// - 使用 AAA 模式（Arrange-Act-Assert）
/// </summary>
public class OutfitCoordinatorTests
{
    private readonly OutfitCoordinator _sut;  // System Under Test
    
    public OutfitCoordinatorTests()
    {
        _sut = new OutfitCoordinator();
    }
    
    [Fact]
    public void CreateOutfit_WhenTemperatureHot_ShouldSelectShortSleeve()
    {
        // Arrange
        var hotWeather = Weather.Create(Temperature.FromCelsius(32), Humidity.FromPercentage(70));
        var clothes = new List<ClothingItem>
        {
            ClothingItem.Create("短袖T恤", ClothingCategory.TShirt, TemperatureRange.ForSummer(), Color.White),
            ClothingItem.Create("長袖襯衫", ClothingCategory.Shirt, TemperatureRange.ForWinter(), Color.Blue),
            ClothingItem.Create("短褲", ClothingCategory.Shorts, TemperatureRange.ForSummer(), Color.Black)
        };
        
        // Act
        var result = _sut.CreateOutfit(clothes, hotWeather, Occasion.Casual);
        
        // Assert
        result.Top.Name.Should().Be("短袖T恤");
        result.Bottom.Name.Should().Be("短褲");
    }
    
    [Fact]
    public void CreateOutfit_WhenNoSuitableClothes_ShouldThrowDomainException()
    {
        // Arrange
        var coldWeather = Weather.Create(Temperature.FromCelsius(-5), Humidity.FromPercentage(50));
        var summerClothes = new List<ClothingItem>
        {
            ClothingItem.Create("背心", ClothingCategory.Tank, TemperatureRange.ForSummer(), Color.White)
        };
        
        // Act & Assert
        Action act = () => _sut.CreateOutfit(summerClothes, coldWeather, Occasion.Casual);
        act.Should().Throw<DomainException>()
            .WithMessage("目前沒有適合的衣物");
    }
}

/// <summary>
/// 架構師範例：Application Layer 單元測試
/// 特點：
/// - 使用 Moq 模擬外部依賴
/// - 測試編排邏輯
/// - 驗證各個依賴被正確呼叫
/// </summary>
public class GetRecommendationHandlerTests
{
    private readonly Mock<IUserRepository> _mockUserRepo;
    private readonly Mock<IWeatherService> _mockWeatherService;
    private readonly Mock<IClothingRepository> _mockClothingRepo;
    private readonly OutfitCoordinator _coordinator;
    private readonly GetRecommendationHandler _sut;
    
    public GetRecommendationHandlerTests()
    {
        _mockUserRepo = new Mock<IUserRepository>();
        _mockWeatherService = new Mock<IWeatherService>();
        _mockClothingRepo = new Mock<IClothingRepository>();
        _coordinator = new OutfitCoordinator();
        
        _sut = new GetRecommendationHandler(
            _mockUserRepo.Object,
            _mockClothingRepo.Object,
            _mockWeatherService.Object,
            _coordinator
        );
    }
    
    [Fact]
    public async Task Handle_WhenValidRequest_ShouldReturnRecommendation()
    {
        // Arrange
        var command = new GetRecommendationCommand("U1234567890");
        var testUser = TestData.CreateUser();
        var testWeather = TestData.CreateHotWeather();
        var testClothes = TestData.CreateSummerWardrobe();
        
        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("U1234567890"))
            .ReturnsAsync(testUser);
        _mockWeatherService.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<Location>()))
            .ReturnsAsync(testWeather);
        _mockClothingRepo.Setup(r => r.GetByUserIdAsync(testUser.Id))
            .ReturnsAsync(testClothes);
        
        // Act
        var result = await _sut.Handle(command, CancellationToken.None);
        
        // Assert
        result.Should().NotBeNull();
        result.TopItemName.Should().NotBeEmpty();
        result.CurrentTemperature.Should().Be(32);
        
        // 驗證依賴被呼叫
        _mockUserRepo.Verify(r => r.GetByLineUserIdAsync("U1234567890"), Times.Once);
        _mockWeatherService.Verify(s => s.GetCurrentWeatherAsync(It.IsAny<Location>()), Times.Once);
    }
}
```

---

## 📄 文件 09：開發路線圖

### **Sprint 規劃（2 週一個 Sprint）**

```markdown
## Sprint 1: 基礎架構與領域層 (Week 1-2)

### 目標
建立專案骨架，完成領域層核心邏輯

### Tasks
- [ ] 建立專案結構（4 個專案）
- [ ] 設定 CI/CD Pipeline（GitHub Actions）
- [ ] 實作 Domain Entities（ClothingItem, User, Outfit）
- [ ] 實作 Value Objects（Temperature, Color, TemperatureRange）
- [ ] 實作 Domain Service（OutfitCoordinator）
- [ ] 撰寫 Domain Layer 單元測試（80% 覆蓋率）

### Definition of Done
- ✅ 所有測試通過
- ✅ Code Review 完成
- ✅ 專案可在本機編譯運行

---

## Sprint 2: Application Layer (Week 3-4)

### 目標
實作使用案例與 DTO

### Tasks
- [ ] 定義 Application Interfaces（IRepository, IServices）
- [ ] 實作 GetRecommendationHandler
- [ ] 實作 UpdateUserPreferenceHandler
- [ ] 設定 FluentValidation
- [ ] 設定 MediatR Pipeline Behaviors
- [ ] 撰寫 Application Layer 單元測試

### Definition of Done
- ✅ Use Cases 可被呼叫（Mock 外部依賴）
- ✅ 測試覆蓋率 > 75%

---

## Sprint 3: Infrastructure Layer (Week 5-6)

### 目標
實作資料持久化與外部服務

### Tasks
- [ ] 設定 EF Core DbContext
- [ ] 實作 Repository Pattern
- [ ] 設定 EF Core Configurations
- [ ] 實作 OpenWeatherMap Service
- [ ] 建立 Database Migrations
- [ ] 撰寫 Integration Tests

### Definition of Done
- ✅ 可連接本機資料庫
- ✅ CRUD 操作正常
- ✅ 外部 API 呼叫成功

---

## Sprint 4: LINE Integration (Week 7-8)

### 目標
整合 LINE Messaging API

### Tasks
- [ ] 註冊 LINE Bot
- [ ] 實作 LineWebhookController
- [ ] 實作 LineMessagingService
- [ ] 設定 Webhook 簽章驗證
- [ ] 實作訊息解析邏輯
- [ ] 本機測試（使用 ngrok）

### Definition of Done
- ✅ LINE Bot 可接收訊息
- ✅ 可回傳推薦結果
- ✅ E2E 測試通過

---

## Sprint 5: Deployment & Monitoring (Week 9-10)

### 目標
部署至生產環境

### Tasks
- [ ] 設定 Azure App Service
- [ ] 設定 Azure SQL Database
- [ ] 設定 Application Insights（監控）
- [ ] 設定 Log 機制（Serilog）
- [ ] 效能測試與優化
- [ ] 撰寫部署文件

### Definition of Done
- ✅ 可在生產環境運作
- ✅ 監控儀表板正常
- ✅ 回應時間 < 3 秒
```

---

## 📄 文件 10：FAQ（常見問題）

### **Q1: 為什麼 Repository 介面要定義在 Application 而非 Domain？**

**A:** 這是 Clean Architecture 社群的兩派觀點：
- **派別 A**：定義在 Domain（認為 Repository 是領域概念）
- **派別 B**：定義在 Application（認為 Repository 是應用層需求）

本專案採用**派別 B**，理由：
1. Domain 應該對持久化一無所知
2. Application 定義「我需要什麼資料」
3. Infrastructure 實作「如何取得資料」

---

### **Q2: 什麼時候該建立新的 Value Object？**

**A:** 當你發現：
1. 多個屬性總是一起出現（如：經度+緯度 → Location）
2. 有業務規則約束（如：Email 需驗證格式）
3. 需要封裝計算邏輯（如：Money 的加減運算）

**範例**：
```csharp
// ❌ 原始型別氾濫（Primitive Obsession）
public class User
{
    public string Email { get; set; }  // 沒有驗證
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

// ✅ 使用 Value Object
public class User
{
    public EmailAddress Email { get; private set; }  // 封裝驗證
    public Location Location { get; private set; }    // 封裝地理邏輯
}
```

---

### **Q3: 應該在哪一層處理交易（Transaction）？**

**A:** 在 **Application Layer**，使用 Unit of Work 模式：

```csharp
public class GetRecommendationHandler
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task Handle(...)
    {
        try
        {
            // 多個 Repository 操作
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.RecommendationHistory.AddAsync(history);
            
            // 一次性提交
            await _unitOfWork.SaveChangesAsync();
        }
        catch
        {
            // 自動 Rollback
            throw;
        }
    }
}
```

---

## 最後的架構師叮嚀

### **給開發團隊的建議**

1. **由內而外開發**
   - 先寫 Domain（最穩定）
   - 再寫 Application（編排）
   - 最後寫 Infrastructure（易變）

2. **嚴格遵守依賴規則**
   - 定期檢查專案參考
   - Code Review 時特別注意

3. **測試優先**
   - Domain 必須 100% 測試
   - Application 至少 75% 覆蓋率

4. **不要過度設計**
   - MVP 階段不需要 Event Sourcing
   - 規則引擎足夠，暫時不用 ML

5. **持續重構**
   - 當發現違反 SOLID 時立即重構
   - 技術債務不要累積

---

## ❓ 身為工程師，您覺得這套文件包：

**A.** 資訊充足，可以開始開發了  
**B.** 還需要補充某些具體細節（請告訴我哪部分）  
**C.** 想看實際的程式碼範例（我幫您生成第一個 Use Case）  
**D.** 想討論某個特定的技術決策  

請告訴我您的想法！