using System;
using Application.Common.Interfaces;
using Application.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

/// <summary>
/// Dependency Injection 設定
/// 架構師說明：
/// - 提供擴展方法讓 Presentation Layer 註冊 Infrastructure 服務
/// - 集中管理所有 Infrastructure 依賴註冊
/// - 設定 EF Core DbContext 與連線字串
/// - 註冊 Repositories 與 Services
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 註冊 Infrastructure Layer 服務
    /// </summary>
    /// <param name="services">服務集合</param>
    /// <param name="configuration">設定</param>
    /// <returns>服務集合</returns>
    /// <remarks>
    /// 使用方式（在 Program.cs）：
    /// <code>
    /// builder.Services.AddInfrastructure(builder.Configuration);
    /// </code>
    /// </remarks>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. 註冊 DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            // 從 appsettings.json 讀取連線字串
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                // 開發環境使用 In-Memory Database（方便測試）
                options.UseInMemoryDatabase("LineBot.ClothingRecommendation");
            }
            else
            {
                // 生產環境使用 SQL Server
                options.UseSqlServer(connectionString);
            }
        });

        // 2. 註冊 Repositories（Scoped: 每個請求一個實例）
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClothingRepository, ClothingRepository>();

        // 3. 註冊 Unit of Work（Scoped: 與 DbContext 生命週期一致）
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // 4. 註冊 HttpClient for WeatherService
        services.AddHttpClient<IWeatherService, ExternalWeatherService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        // 架構師備註：
        // - AddHttpClient: 註冊 HttpClient 並使用 HttpClientFactory 管理
        //   優點：
        //   1. 自動管理 HttpClient 生命週期，避免 Socket 耗盡
        //   2. 支援 Polly 整合（Retry, Circuit Breaker）
        //   3. 支援 Named/Typed Client 模式
        // - Scoped: 每個 HTTP 請求一個實例，適合有狀態的服務（如 DbContext）
        // - Transient: 每次注入都建立新實例，適合輕量無狀態的服務

        return services;
    }
}
