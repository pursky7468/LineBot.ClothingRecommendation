using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// 使用者 Repository 介面
/// 架構師說明：
/// - 定義在 Application Layer（而非 Domain）
/// - Application 定義「需要什麼資料」
/// - Infrastructure 實作「如何取得資料」
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// 根據內部 ID 取得使用者
    /// </summary>
    /// <param name="id">使用者內部 ID</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>使用者實體，若不存在則為 null</returns>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根據 LINE 使用者 ID 取得使用者
    /// </summary>
    /// <param name="lineUserId">LINE Platform 的使用者 ID</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>使用者實體，若不存在則為 null</returns>
    Task<User?> GetByLineUserIdAsync(string lineUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 新增使用者
    /// </summary>
    /// <param name="user">使用者實體</param>
    /// <param name="cancellationToken">取消權杖</param>
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新使用者
    /// </summary>
    /// <param name="user">使用者實體</param>
    /// <param name="cancellationToken">取消權杖</param>
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}
