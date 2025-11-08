using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence;

/// <summary>
/// EF Core Design-Time DbContext Factory
/// 架構師說明：
/// - 讓 EF Core Migrations 工具在設計階段能夠建立 DbContext
/// - 只用於開發時期的 Migration 命令
/// - 執行時期使用 DependencyInjection.cs 的設定
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        // 設計階段使用 SQL Server LocalDB 進行 Migration
        // 注意：InMemory Database 不支援 Migrations
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=LineBot.ClothingRecommendation;Trusted_Connection=True;");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
