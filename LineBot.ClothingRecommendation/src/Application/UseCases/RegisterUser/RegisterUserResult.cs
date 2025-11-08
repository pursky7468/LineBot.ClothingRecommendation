namespace Application.UseCases.RegisterUser;

/// <summary>
/// 註冊使用者結果
/// </summary>
public record RegisterUserResult
{
    /// <summary>
    /// 使用者 ID
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// LINE 使用者 ID
    /// </summary>
    public string LineUserId { get; init; }

    /// <summary>
    /// 顯示名稱
    /// </summary>
    public string DisplayName { get; init; }

    /// <summary>
    /// 位置
    /// </summary>
    public string? Location { get; init; }

    /// <summary>
    /// 是否為新使用者
    /// </summary>
    public bool IsNewUser { get; init; }

    /// <summary>
    /// 註冊/更新時間
    /// </summary>
    public DateTime UpdatedAt { get; init; }

    public RegisterUserResult(
        Guid userId,
        string lineUserId,
        string displayName,
        string? location,
        bool isNewUser,
        DateTime updatedAt)
    {
        UserId = userId;
        LineUserId = lineUserId;
        DisplayName = displayName;
        Location = location;
        IsNewUser = isNewUser;
        UpdatedAt = updatedAt;
    }

    /// <summary>
    /// 從 Domain Entity 建立 DTO
    /// </summary>
    public static RegisterUserResult FromDomain(Domain.Entities.User user, bool isNewUser)
    {
        return new RegisterUserResult(
            user.Id,
            user.LineUserId,
            user.DisplayName,
            user.Location,
            isNewUser,
            user.UpdatedAt
        );
    }
}
