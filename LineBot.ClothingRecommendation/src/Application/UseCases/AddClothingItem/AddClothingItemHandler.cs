using Application.Common.Interfaces;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.UseCases.AddClothingItem;

/// <summary>
/// 新增衣物 Handler
/// 架構師說明：
/// - 從 LineUserId 查詢使用者取得 OwnerId
/// - 建立 ClothingItem Entity（使用 Factory Method）
/// - 儲存到 Repository
/// - 回傳新增結果
/// </summary>
public class AddClothingItemHandler : IRequestHandler<AddClothingItemCommand, AddClothingItemResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IClothingRepository _clothingRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddClothingItemHandler(
        IUserRepository userRepository,
        IClothingRepository clothingRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _clothingRepository = clothingRepository ?? throw new ArgumentNullException(nameof(clothingRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<AddClothingItemResult> Handle(
        AddClothingItemCommand request,
        CancellationToken cancellationToken)
    {
        // 1. 查詢使用者（取得 OwnerId）
        var user = await _userRepository.GetByLineUserIdAsync(
            request.LineUserId,
            cancellationToken);

        if (user == null)
        {
            throw new UserNotFoundException(request.LineUserId);
        }

        // 2. 建立 Value Objects
        var temperatureRange = TemperatureRange.FromRange(
            request.MinTemperature,
            request.MaxTemperature);

        var primaryColor = Color.FromHex(request.PrimaryColorHex);

        // 3. 建立 ClothingItem Entity
        var clothingItem = ClothingItem.Create(
            user.Id,
            request.Name,
            request.Category,
            temperatureRange,
            primaryColor);

        // 4. 儲存到 Repository
        await _clothingRepository.AddAsync(clothingItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. 回傳結果
        return AddClothingItemResult.FromDomain(clothingItem);
    }
}
