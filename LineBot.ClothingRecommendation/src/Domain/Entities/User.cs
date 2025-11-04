using Domain.Exceptions;

namespace Domain.Entities;

/// <summary>
/// 使用者實體（聚合根）
/// 代表 LINE Bot 的使用者
/// 
/// 設計重點：
/// 1. 有唯一識別碼（Id）- Entity 特性
/// 2. 有時間戳記（CreatedAt, UpdatedAt）- 追蹤生命週期
/// 3. 有外部識別碼（LineUserId）- 與 LINE 平台整合
/// 4. 未來可能控制 UserPreference - Aggregate Root 特性
/// </summary>
public class User
{
    // ==================== 屬性 ====================
    
    /// <summary>
    /// 唯一識別碼（Entity 核心特徵）
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// LINE 平台的使用者 ID（外部系統的唯一識別）
    /// 對應 LINE Webhook 事件中的 userId
    /// </summary>
    public string LineUserId { get; private set; }

    /// <summary>
    /// 顯示名稱（使用者在 LINE 上的名稱）
    /// </summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// 位置（用於天氣查詢）
    /// 暫時使用 string，未來可改為 Location Value Object
    /// </summary>
    public string Location { get; private set; }

    /// <summary>
    /// 建立時間（UTC）
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 最後更新時間（UTC）
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    // ==================== 建構函數 ====================
    
    /// <summary>
    /// 私有建構函數（防止外部直接 new）
    /// 確保所有 User 實例都透過 Create 工廠方法建立
    /// </summary>
    private User() { }

    // ==================== 工廠方法 ====================
    
    /// <summary>
    /// 建立新使用者（唯一的建立入口）
    /// </summary>
    /// <param name="lineUserId">LINE 平台的使用者 ID</param>
    /// <param name="displayName">顯示名稱</param>
    /// <param name="location">位置（可選）</param>
    /// <returns>新建立的 User 實例</returns>
    /// <exception cref="DomainException">當業務規則驗證失敗時</exception>
    public static User Create(
        string lineUserId,
        string displayName,
        string location)
    {
        // 業務規則 1：LINE User ID 不可為空
        if (string.IsNullOrWhiteSpace(lineUserId))
        {
            throw new DomainException(
                "LINE 使用者 ID 不可為空",
                "INVALID_LINE_USER_ID");
        }

        // 業務規則 2：顯示名稱不可為空
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new DomainException(
                "顯示名稱不可為空",
                "INVALID_DISPLAY_NAME");
        }

        // Location 可以為空（使用者可能還沒設定位置）

        // 建立實例
        var now = DateTime.UtcNow;  // ← 使用 UTC 時間（避免時區問題）
        
        return new User
        {
            Id = Guid.NewGuid(),
            LineUserId = lineUserId,
            DisplayName = displayName,
            Location = location,
            CreatedAt = now,
            UpdatedAt = now  // ← 建立時，CreatedAt = UpdatedAt
        };
    }

    // ==================== 業務方法 ====================
    
    /// <summary>
    /// 更新顯示名稱
    /// </summary>
    /// <param name="newDisplayName">新的顯示名稱</param>
    /// <exception cref="DomainException">當新名稱無效時</exception>
    public void UpdateDisplayName(string newDisplayName)
    {
        // 驗證業務規則
        if (string.IsNullOrWhiteSpace(newDisplayName))
        {
            throw new DomainException(
                "顯示名稱不可為空",
                "INVALID_DISPLAY_NAME");
        }

        // 更新狀態
        DisplayName = newDisplayName;
        UpdatedAt = DateTime.UtcNow;  // ← 更新時間戳記
    }

    /// <summary>
    /// 更新位置
    /// </summary>
    /// <param name="newLocation">新的位置</param>
    public void UpdateLocation(string newLocation)
    {
        // Location 可以為 null 或空白（使用者可以清除位置）
        Location = newLocation;
        UpdatedAt = DateTime.UtcNow;  // ← 更新時間戳記
    }
}
