using MediatR;

namespace Application.UseCases.RegisterUser;

/// <summary>
/// 註冊使用者 Command
/// 架構師說明：
/// - 新使用者第一次使用 LINE Bot 時觸發
/// - 如果使用者已存在，則更新其資料
/// - LineUserId 是唯一識別碼（來自 LINE Platform）
/// </summary>
public record RegisterUserCommand : IRequest<RegisterUserResult>
{
    /// <summary>
    /// LINE 使用者 ID（必填）
    /// </summary>
    public string LineUserId { get; init; }

    /// <summary>
    /// 顯示名稱（必填）
    /// </summary>
    public string DisplayName { get; init; }

    /// <summary>
    /// 位置/城市（選填，預設為 null）
    /// </summary>
    public string? Location { get; init; }

    public RegisterUserCommand(string lineUserId, string displayName, string? location = null)
    {
        LineUserId = lineUserId;
        DisplayName = displayName;
        Location = location;
    }
}
