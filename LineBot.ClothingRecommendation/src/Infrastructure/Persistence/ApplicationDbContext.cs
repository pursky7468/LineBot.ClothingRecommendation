using System.Reflection;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Application DbContext
/// 架構師說明：
/// - 管理 Domain Entities 的資料庫映射
/// - 使用 Entity Configurations 分離映射邏輯
/// - 提供 DbSet 供 Repository 使用
/// - 透過 DI 注入 DbContextOptions
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// 使用者資料集
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// 衣物資料集
    /// </summary>
    public DbSet<ClothingItem> ClothingItems => Set<ClothingItem>();

    /// <summary>
    /// 配置 Entity 映射
    /// </summary>
    /// <param name="modelBuilder">模型建構器</param>
    /// <remarks>
    /// 架構師備註：
    /// - 使用 ApplyConfigurationsFromAssembly 自動套用所有 IEntityTypeConfiguration
    /// - Entity Configurations 放在 Persistence/Configurations 資料夾
    /// - 分離 DbContext 與映射邏輯，提升可維護性
    /// </remarks>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 自動套用所有 IEntityTypeConfiguration
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
