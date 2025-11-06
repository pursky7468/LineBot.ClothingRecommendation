using Application.DTOs;
using Domain.Enums;
using MediatR;

namespace Application.UseCases.GetRecommendation;

/// <summary>
/// 取得穿搭推薦 Command
/// 架構師說明：
/// - 使用 MediatR 的 IRequest 介面
/// - Command 攜帶所有必要參數
/// - 不包含業務邏輯（業務邏輯在 Handler）
/// - 建構函數進行基本驗證（非 null 檢查）
/// </summary>
public class GetRecommendationCommand : IRequest<RecommendationDto>
{
    /// <summary>
    /// LINE 使用者 ID
    /// </summary>
    public string LineUserId { get; }

    /// <summary>
    /// 請求的場合（可選）
    /// </summary>
    /// <remarks>
    /// 架構師備註：
    /// - 若為 null，Handler 會使用預設值（Casual）
    /// - 未來可能從使用者的偏好設定取得預設值
    /// </remarks>
    public Occasion? RequestedOccasion { get; }

    /// <summary>
    /// 建構函數
    /// </summary>
    /// <param name="lineUserId">LINE 使用者 ID</param>
    /// <param name="requestedOccasion">請求的場合（可選）</param>
    /// <exception cref="ArgumentException">當 LineUserId 為空時</exception>
    public GetRecommendationCommand(string lineUserId, Occasion? requestedOccasion = null)
    {
        if (string.IsNullOrWhiteSpace(lineUserId))
            throw new ArgumentException("LineUserId 不可為空", nameof(lineUserId));

        LineUserId = lineUserId;
        RequestedOccasion = requestedOccasion;
    }
}
