using FluentValidation;
using MediatR;

namespace Application.Common.Behaviors;

/// <summary>
/// MediatR Validation Pipeline Behavior
/// 架構師說明：
/// - 在 Handler 執行前自動驗證 Request
/// - 使用 FluentValidation 進行驗證
/// - 驗證失敗時拋出 ValidationException
/// - 需在 DI Container 註冊為 Pipeline Behavior
/// </summary>
/// <remarks>
/// 註冊方式（在 Program.cs 或 Startup.cs）：
/// <code>
/// services.AddMediatR(cfg => {
///     cfg.RegisterServicesFromAssembly(typeof(GetRecommendationHandler).Assembly);
///     cfg.AddBehavior(typeof(IPipelineBehavior&lt;,&gt;), typeof(ValidationBehavior&lt;,&gt;));
/// });
/// services.AddValidatorsFromAssembly(typeof(GetRecommendationValidator).Assembly);
/// </code>
/// </remarks>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <summary>
    /// Pipeline 處理方法
    /// </summary>
    /// <param name="request">請求</param>
    /// <param name="next">下一個 Pipeline 步驟</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>回應</returns>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // 若沒有註冊任何驗證器，直接執行下一步
        if (!_validators.Any())
        {
            return await next();
        }

        // 建立驗證 Context
        var context = new ValidationContext<TRequest>(request);

        // 執行所有驗證器
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        // 收集所有驗證錯誤
        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        // 若有驗證錯誤，拋出例外
        if (failures.Any())
        {
            throw new ValidationException(failures);
        }

        // 驗證通過，執行下一步（Handler）
        return await next();
    }
}
