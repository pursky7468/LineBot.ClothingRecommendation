namespace Application.Exceptions;

/// <summary>
/// 使用者不存在例外
/// 架構師說明：
/// - 這是 Application Layer 的例外（非 Domain）
/// - 表示應用程式層面的錯誤（找不到資源）
/// - Presentation Layer 應將此例外映射為 HTTP 404
/// </summary>
public class UserNotFoundException : ApplicationException
{
    /// <summary>
    /// LINE 使用者 ID
    /// </summary>
    public string LineUserId { get; }

    /// <summary>
    /// 建構函數
    /// </summary>
    /// <param name="lineUserId">LINE 使用者 ID</param>
    public UserNotFoundException(string lineUserId)
        : base($"找不到使用者：{lineUserId}")
    {
        LineUserId = lineUserId;
    }

    /// <summary>
    /// 建構函數（使用內部 ID）
    /// </summary>
    /// <param name="userId">使用者內部 ID</param>
    public UserNotFoundException(Guid userId)
        : base($"找不到使用者 ID：{userId}")
    {
        LineUserId = userId.ToString();
    }
}
