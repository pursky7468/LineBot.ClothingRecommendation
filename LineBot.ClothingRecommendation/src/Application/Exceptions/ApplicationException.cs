namespace Application.Exceptions;

/// <summary>
/// Application Layer 基礎例外類別
/// 架構師說明：
/// - 繼承自 System.Exception
/// - Application Layer 的所有自定義例外都應繼承此類別
/// - 與 DomainException 區分：
///   - DomainException: 業務規則違反
///   - ApplicationException: 應用層錯誤（如資源不存在、權限不足）
/// </summary>
public class ApplicationException : Exception
{
    /// <summary>
    /// 建構函數
    /// </summary>
    /// <param name="message">錯誤訊息</param>
    public ApplicationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// 建構函數（包含內部例外）
    /// </summary>
    /// <param name="message">錯誤訊息</param>
    /// <param name="innerException">內部例外</param>
    public ApplicationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
