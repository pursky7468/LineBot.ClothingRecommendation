using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

/// <summary>
/// Application Layer Dependency Injection
/// 架構師說明：
/// - 提供擴展方法讓 Presentation Layer 註冊 Application 服務
/// - 集中管理 MediatR 與 FluentValidation 設定
/// - 注冊 ValidationBehavior 到 MediatR Pipeline
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 註冊 Application Layer 服務
    /// </summary>
    /// <param name="services">服務集合</param>
    /// <returns>服務集合</returns>
    /// <remarks>
    /// 使用方式（在 Program.cs）：
    /// <code>
    /// builder.Services.AddApplication();
    /// </code>
    /// </remarks>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 1. 註冊 MediatR（Command/Query Handler）
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        // 2. 註冊 FluentValidation Validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 3. 註冊 MediatR Pipeline Behaviors
        // 架構師備註：ValidationBehavior 會在 Handler 執行前自動驗證 Command/Query
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Common.Behaviors.ValidationBehavior<,>));

        return services;
    }
}
