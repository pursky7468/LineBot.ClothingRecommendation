using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// 衣物品項 Repository 介面
/// 架構師說明：
/// - 提供多種查詢方式（全部、僅啟用）
/// - 支援使用者範圍查詢（單一使用者的衣物）
/// </summary>
public interface IClothingRepository
{
    /// <summary>
    /// 根據使用者 ID 取得所有衣物（包含未啟用）
    /// </summary>
    /// <param name="userId">使用者 ID</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>衣物品項集合</returns>
    Task<IEnumerable<ClothingItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根據使用者 ID 取得啟用的衣物
    /// 架構師備註：這是最常用的查詢，推薦功能只需要啟用的衣物
    /// </summary>
    /// <param name="userId">使用者 ID</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>啟用的衣物品項集合</returns>
    Task<IEnumerable<ClothingItem>> GetActiveItemsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根據 ID 取得衣物品項
    /// </summary>
    /// <param name="id">衣物品項 ID</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>衣物品項，若不存在則為 null</returns>
    Task<ClothingItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 新增衣物品項
    /// </summary>
    /// <param name="clothingItem">衣物品項實體</param>
    /// <param name="cancellationToken">取消權杖</param>
    Task AddAsync(ClothingItem clothingItem, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新衣物品項
    /// </summary>
    /// <param name="clothingItem">衣物品項實體</param>
    /// <param name="cancellationToken">取消權杖</param>
    Task UpdateAsync(ClothingItem clothingItem, CancellationToken cancellationToken = default);
}
