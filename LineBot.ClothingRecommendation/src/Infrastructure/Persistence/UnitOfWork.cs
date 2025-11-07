using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;

namespace Infrastructure.Persistence;

/// <summary>
/// Unit of Work 實作
/// 架構師說明：
/// - 實作 Application Layer 定義的 IUnitOfWork 介面
/// - 封裝 DbContext.SaveChangesAsync 方法
/// - 管理交易一致性（多個 Repository 操作在同一交易中）
/// - 確保所有變更一起提交或一起回滾
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// 儲存所有變更至資料庫
    /// </summary>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>受影響的資料列數</returns>
    /// <remarks>
    /// 架構師備註：
    /// - EF Core 會自動開啟交易
    /// - 所有追蹤的變更（Add, Update, Remove）會一起提交
    /// - 若發生錯誤，所有變更會自動回滾
    /// - 回傳受影響的資料列數，可用於驗證
    /// </remarks>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
