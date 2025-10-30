namespace Domain.Exceptions;

/// <summary>
/// 領域例外：當違反業務規則時拋出
/// 用途：與技術性例外（如 NullReferenceException）區分
/// 
/// 使用時機：
/// - 溫度低於絕對零度
/// - 溫度範圍的 Min > Max
/// - 衣物名稱為空
/// - 等任何「業務規則違反」的情況
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// 錯誤代碼（可選，用於前端多語系或錯誤追蹤）
    /// 例如："INVALID_TEMPERATURE", "EMPTY_NAME"
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// 建構函數：只有錯誤訊息
    /// </summary>
    /// <param name="message">給使用者看的錯誤訊息</param>
    /// <param name="errorCode">錯誤代碼（可選）</param>
    public DomainException(string message, string? errorCode = null)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// 建構函數：包含內部例外（用於包裝其他錯誤）
    /// </summary>
    /// <param name="message">給使用者看的錯誤訊息</param>
    /// <param name="innerException">內部例外</param>
    /// <param name="errorCode">錯誤代碼（可選）</param>
    public DomainException(string message, Exception innerException, string? errorCode = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}