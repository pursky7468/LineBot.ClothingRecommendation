using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Domain.DomainServices;
using Domain.Enums;
using MediatR;

namespace Application.UseCases.GetRecommendation;

/// <summary>
/// 取得穿搭推薦 Handler
/// 架構師說明：
/// - 這是 Application Layer 的核心使用案例
/// - 負責編排業務流程，不包含業務規則
/// - 業務規則在 Domain Layer（OutfitCoordinator）
/// - 使用 Dependency Injection 注入所有依賴
/// </summary>
public class GetRecommendationHandler : IRequestHandler<GetRecommendationCommand, RecommendationDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IClothingRepository _clothingRepository;
    private readonly IWeatherService _weatherService;
    private readonly OutfitCoordinator _outfitCoordinator;

    /// <summary>
    /// 建構函數
    /// </summary>
    /// <remarks>
    /// 架構師備註：
    /// - 所有依賴透過建構函數注入
    /// - OutfitCoordinator 是 Domain Service，無狀態，可註冊為 Singleton
    /// - Repository 和 Service 由 Infrastructure 實作
    /// </remarks>
    public GetRecommendationHandler(
        IUserRepository userRepository,
        IClothingRepository clothingRepository,
        IWeatherService weatherService,
        OutfitCoordinator outfitCoordinator)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _clothingRepository = clothingRepository ?? throw new ArgumentNullException(nameof(clothingRepository));
        _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
        _outfitCoordinator = outfitCoordinator ?? throw new ArgumentNullException(nameof(outfitCoordinator));
    }

    /// <summary>
    /// 處理取得推薦請求
    /// </summary>
    /// <param name="request">推薦請求 Command</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>推薦結果 DTO</returns>
    /// <remarks>
    /// 架構師備註：
    /// 流程說明：
    /// 1. 根據 LINE User ID 取得使用者
    /// 2. 根據使用者位置取得天氣
    /// 3. 取得使用者的啟用衣物
    /// 4. 呼叫 Domain Service 產生推薦
    /// 5. 轉換為 DTO 回傳
    ///
    /// 錯誤處理：
    /// - 使用者不存在 → UserNotFoundException
    /// - 沒有適合衣物 → DomainException（由 OutfitCoordinator 拋出）
    /// </remarks>
    public async Task<RecommendationDto> Handle(GetRecommendationCommand request, CancellationToken cancellationToken)
    {
        // 步驟 1: 取得使用者
        var user = await _userRepository.GetByLineUserIdAsync(request.LineUserId, cancellationToken);

        if (user == null)
        {
            throw new UserNotFoundException(request.LineUserId);
        }

        // 步驟 2: 取得天氣資訊
        // TODO: 未來應該使用 user.Location，目前使用預設位置
        var location = user.Location ?? "Taipei";  // 預設台北
        var weather = await _weatherService.GetCurrentWeatherAsync(location, cancellationToken);

        // 步驟 3: 取得使用者的啟用衣物
        var availableClothes = await _clothingRepository.GetActiveItemsByUserIdAsync(user.Id, cancellationToken);

        // 步驟 4: 使用 Domain Service 產生推薦
        var occasion = request.RequestedOccasion ?? Occasion.Casual;  // 預設休閒場合
        var outfit = _outfitCoordinator.CreateOutfit(availableClothes, weather, occasion);

        // 步驟 5: 轉換為 DTO
        var dto = RecommendationDto.FromDomain(outfit, weather);

        return dto;
    }
}
