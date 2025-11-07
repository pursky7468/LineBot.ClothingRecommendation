using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// ClothingItem Repository 實作
/// 架構師說明：
/// - 實作 Application Layer 定義的 IClothingRepository 介面
/// - 支援使用者範圍查詢（根據 OwnerId 過濾）
/// - 支援啟用狀態過濾（IsActive）
/// - 所有查詢使用 AsNoTracking 提升效能
/// </summary>
public class ClothingRepository : IClothingRepository
{
    private readonly ApplicationDbContext _context;

    public ClothingRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// 根據使用者 ID 取得所有衣物（包含未啟用）
    /// </summary>
    public async Task<IEnumerable<ClothingItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        return await _context.ClothingItems
            .AsNoTracking()
            .Where(c => c.OwnerId == userId)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根據使用者 ID 取得啟用的衣物
    /// </summary>
    /// <remarks>
    /// 架構師備註：
    /// - 這是推薦功能最常用的查詢
    /// - 只回傳 IsActive = true 的衣物
    /// - OwnerId 索引確保查詢效能
    /// </remarks>
    public async Task<IEnumerable<ClothingItem>> GetActiveItemsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        return await _context.ClothingItems
            .AsNoTracking()
            .Where(c => c.OwnerId == userId && c.IsActive)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根據 ID 取得衣物品項
    /// </summary>
    public async Task<ClothingItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Clothing item ID cannot be empty", nameof(id));

        return await _context.ClothingItems
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// 新增衣物品項
    /// </summary>
    public async Task AddAsync(ClothingItem clothingItem, CancellationToken cancellationToken = default)
    {
        if (clothingItem == null)
            throw new ArgumentNullException(nameof(clothingItem));

        await _context.ClothingItems.AddAsync(clothingItem, cancellationToken);
        // 架構師備註：不在此呼叫 SaveChanges，由 UnitOfWork 統一管理
    }

    /// <summary>
    /// 更新衣物品項
    /// </summary>
    public Task UpdateAsync(ClothingItem clothingItem, CancellationToken cancellationToken = default)
    {
        if (clothingItem == null)
            throw new ArgumentNullException(nameof(clothingItem));

        _context.ClothingItems.Update(clothingItem);
        // 架構師備註：Update 只標記為已修改，SaveChanges 時才真正寫入資料庫
        return Task.CompletedTask;
    }
}
