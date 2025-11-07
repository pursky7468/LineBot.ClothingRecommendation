using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// User Repository 實作
/// 架構師說明：
/// - 實作 Application Layer 定義的 IUserRepository 介面
/// - 使用 EF Core 進行資料存取
/// - 所有查詢使用 AsNoTracking 提升效能（讀取操作）
/// - 更新操作使用 Update 方法標記為已修改
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// 根據內部 ID 取得使用者
    /// </summary>
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(id));

        return await _context.Users
            .AsNoTracking()  // 唯讀查詢，不追蹤變更
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <summary>
    /// 根據 LINE User ID 取得使用者
    /// </summary>
    /// <remarks>
    /// 架構師備註：
    /// - 這是最常用的查詢方式（LINE Webhook 提供的是 LineUserId）
    /// - LineUserId 有唯一索引，查詢效能佳
    /// </remarks>
    public async Task<User?> GetByLineUserIdAsync(string lineUserId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(lineUserId))
            throw new ArgumentException("LINE User ID cannot be empty", nameof(lineUserId));

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.LineUserId == lineUserId, cancellationToken);
    }

    /// <summary>
    /// 新增使用者
    /// </summary>
    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        await _context.Users.AddAsync(user, cancellationToken);
        // 架構師備註：不在此呼叫 SaveChanges，由 UnitOfWork 統一管理
    }

    /// <summary>
    /// 更新使用者
    /// </summary>
    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        _context.Users.Update(user);
        // 架構師備註：Update 只標記為已修改，SaveChanges 時才真正寫入資料庫
        return Task.CompletedTask;
    }
}
