using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Exceptions;
using Application.Interfaces;
using Application.UseCases.GetRecommendation;
using Domain.DomainServices;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace Application.Tests.UseCases;

/// <summary>
/// GetRecommendationHandler 測試
/// 架構師說明：
/// - 使用 Moq 模擬所有外部依賴
/// - 測試編排邏輯，不測試 Domain 邏輯
/// - 驗證依賴被正確呼叫
/// - 測試涵蓋：成功案例、錯誤處理、邊界條件
/// </summary>
public class GetRecommendationHandlerTests
{
    private readonly Mock<IUserRepository> _mockUserRepo;
    private readonly Mock<IWeatherService> _mockWeatherService;
    private readonly Mock<IClothingRepository> _mockClothingRepo;
    private readonly OutfitCoordinator _coordinator;
    private readonly GetRecommendationHandler _sut;  // System Under Test

    public GetRecommendationHandlerTests()
    {
        _mockUserRepo = new Mock<IUserRepository>();
        _mockWeatherService = new Mock<IWeatherService>();
        _mockClothingRepo = new Mock<IClothingRepository>();
        _coordinator = new OutfitCoordinator();

        _sut = new GetRecommendationHandler(
            _mockUserRepo.Object,
            _mockClothingRepo.Object,
            _mockWeatherService.Object,
            _coordinator
        );
    }

    #region 成功案例測試

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldReturnRecommendation()
    {
        // Arrange
        var command = new GetRecommendationCommand("U1234567890", Occasion.Casual);
        var testUser = CreateTestUser();
        var testWeather = CreateHotWeather();
        var testClothes = CreateSummerWardrobe();

        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("U1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testUser);
        _mockWeatherService.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(testWeather);
        _mockClothingRepo.Setup(r => r.GetActiveItemsByUserIdAsync(testUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testClothes);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TopItemName.Should().NotBeEmpty();
        result.BottomItemName.Should().NotBeEmpty();
        result.CurrentTemperature.Should().Be(32);
        result.Occasion.Should().Be("休閒");
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCallAllDependencies()
    {
        // Arrange
        var command = new GetRecommendationCommand("U1234567890");
        var testUser = CreateTestUser();
        var testWeather = CreateHotWeather();
        var testClothes = CreateSummerWardrobe();

        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("U1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testUser);
        _mockWeatherService.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(testWeather);
        _mockClothingRepo.Setup(r => r.GetActiveItemsByUserIdAsync(testUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testClothes);

        // Act
        await _sut.Handle(command, CancellationToken.None);

        // Assert
        _mockUserRepo.Verify(r => r.GetByLineUserIdAsync("U1234567890", It.IsAny<CancellationToken>()), Times.Once);
        _mockWeatherService.Verify(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockClothingRepo.Verify(r => r.GetActiveItemsByUserIdAsync(testUser.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenOccasionNotProvided_ShouldUseCasualAsDefault()
    {
        // Arrange
        var command = new GetRecommendationCommand("U1234567890");  // 沒有提供 Occasion
        var testUser = CreateTestUser();
        var testWeather = CreateHotWeather();
        var testClothes = CreateSummerWardrobe();

        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("U1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testUser);
        _mockWeatherService.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(testWeather);
        _mockClothingRepo.Setup(r => r.GetActiveItemsByUserIdAsync(testUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testClothes);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Occasion.Should().Be("休閒");  // 預設應該是 Casual
    }

    [Fact]
    public async Task Handle_WhenUserLocationIsNull_ShouldUseTaipeiAsDefault()
    {
        // Arrange
        var command = new GetRecommendationCommand("U1234567890");
        var testUser = User.Create("U1234567890", "測試使用者", null);  // Location 為 null
        var testWeather = CreateHotWeather();
        var testClothes = CreateSummerWardrobe();

        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("U1234567890", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testUser);
        _mockWeatherService.Setup(s => s.GetCurrentWeatherAsync("Taipei", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testWeather);
        _mockClothingRepo.Setup(r => r.GetActiveItemsByUserIdAsync(testUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testClothes);

        // Act
        await _sut.Handle(command, CancellationToken.None);

        // Assert
        _mockWeatherService.Verify(s => s.GetCurrentWeatherAsync("Taipei", It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region 錯誤處理測試

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowUserNotFoundException()
    {
        // Arrange
        var command = new GetRecommendationCommand("NonExistentUser");

        _mockUserRepo.Setup(r => r.GetByLineUserIdAsync("NonExistentUser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _sut.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UserNotFoundException>()
            .Where(ex => ex.LineUserId == "NonExistentUser");

        // 驗證：找不到使用者時，不應該呼叫其他服務
        _mockWeatherService.Verify(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockClothingRepo.Verify(r => r.GetActiveItemsByUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region Helper Methods（測試資料建立）

    private static User CreateTestUser()
    {
        return User.Create("U1234567890", "測試使用者", "Taipei");
    }

    private static Weather CreateHotWeather()
    {
        return Weather.Create(Temperature.FromCelsius(32));
    }

    private static List<ClothingItem> CreateSummerWardrobe()
    {
        var ownerId = Guid.NewGuid();
        var tempRange = TemperatureRange.FromRange(25, 35);

        return new List<ClothingItem>
        {
            ClothingItem.Create(
                ownerId,
                "短袖T恤",
                ClothingCategory.Top,
                tempRange,
                Color.White
            ),
            ClothingItem.Create(
                ownerId,
                "短褲",
                ClothingCategory.Bottom,
                tempRange,
                Color.Black
            )
        };
    }

    #endregion
}
