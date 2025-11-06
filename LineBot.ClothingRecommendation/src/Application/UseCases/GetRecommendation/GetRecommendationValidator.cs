using FluentValidation;

namespace Application.UseCases.GetRecommendation;

/// <summary>
/// GetRecommendationCommand 驗證器
/// 架構師說明：
/// - 使用 FluentValidation 定義驗證規則
/// - 驗證邏輯與 Command 分離（Single Responsibility）
/// - 透過 ValidationBehavior 在 MediatR Pipeline 中執行
/// </summary>
public class GetRecommendationValidator : AbstractValidator<GetRecommendationCommand>
{
    public GetRecommendationValidator()
    {
        // 驗證 LineUserId 不可為空
        RuleFor(x => x.LineUserId)
            .NotEmpty()
            .WithMessage("LINE 使用者 ID 不可為空")
            .NotNull()
            .WithMessage("LINE 使用者 ID 不可為 null");

        // 架構師備註：
        // RequestedOccasion 是可選的，所以不需要驗證
        // 若未來 Occasion 增加更多值，可在此增加驗證規則
    }
}
