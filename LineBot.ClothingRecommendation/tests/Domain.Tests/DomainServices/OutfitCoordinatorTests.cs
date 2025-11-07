using Domain.DomainServices;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.DomainServices;

/// <summary>
/// OutfitCoordinator Domain Service 測試
/// </summary>
public class OutfitCoordinatorTests
{
    private readonly OutfitCoordinator _sut;  // System Under Test

    public OutfitCoordinatorTests()
    {
        _sut = new OutfitCoordinator();
    }

    #region 成功案例測試

    [Fact]
    public void CreateOutfit_WithSuitableTopAndBottom_ShouldReturnOutfit()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var ownerId = Guid.NewGuid();
        var top = ClothingItem.Create(
            ownerId,
            "夏季T恤",
            ClothingCategory.Top,
            TemperatureRange.FromRange(20, 30),
            Color.White);

        var bottom = ClothingItem.Create(
            ownerId,
            "牛仔褲",
            ClothingCategory.Bottom,
            TemperatureRange.FromRange(20, 30),
            Color.Blue);

        var items = new[] { top, bottom };

        // Act
        var result = _sut.CreateOutfit(items, weather, occasion);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Top.Should().Be(top);
        result.Bottom.Should().Be(bottom);
        result.Weather.Should().Be(weather);
        result.Occasion.Should().Be(occasion);
    }

    [Fact]
    public void CreateOutfit_WithMultipleSuitableItems_ShouldSelectOne()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var top1 = ClothingItem.Create(Guid.NewGuid(), "T恤1", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var top2 = ClothingItem.Create(Guid.NewGuid(), "T恤2", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.Black);
        var bottom1 = ClothingItem.Create(Guid.NewGuid(), "褲子1", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var bottom2 = ClothingItem.Create(Guid.NewGuid(), "褲子2", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Black);

        var items = new[] { top1, top2, bottom1, bottom2 };

        // Act
        var result = _sut.CreateOutfit(items, weather, occasion);

        // Assert
        result.Should().NotBeNull();
        result.Top.Should().NotBeNull();
        result.Bottom.Should().NotBeNull();
        result.Top.Category.Should().Be(ClothingCategory.Top);
        result.Bottom.Category.Should().Be(ClothingCategory.Bottom);
    }

    #endregion

    #region 錯誤案例測試

    [Fact]
    public void CreateOutfit_WithNoSuitableTemperature_ShouldThrowException()
    {
        // Arrange
        var coldWeather = Weather.Create(Temperature.FromCelsius(5));  // 很冷
        var occasion = Occasion.Casual;

        // 只有夏天衣物
        var summerTop = ClothingItem.Create(Guid.NewGuid(), "短袖", ClothingCategory.Top, TemperatureRange.FromRange(25, 35), Color.White);
        var summerBottom = ClothingItem.Create(Guid.NewGuid(), "短褲", ClothingCategory.Bottom, TemperatureRange.FromRange(25, 35), Color.Blue);

        var items = new[] { summerTop, summerBottom };

        // Act
        Action act = () => _sut.CreateOutfit(items, coldWeather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_SUITABLE_ITEMS");
    }

    [Fact]
    public void CreateOutfit_WithOnlyTop_ShouldThrowException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);

        var items = new[] { top };  // 只有上衣

        // Act
        Action act = () => _sut.CreateOutfit(items, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_AVAILABLE_BOTTOM");
    }

    [Fact]
    public void CreateOutfit_WithOnlyBottom_ShouldThrowException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);

        var items = new[] { bottom };  // 只有下著

        // Act
        Action act = () => _sut.CreateOutfit(items, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_AVAILABLE_TOP");
    }

    [Fact]
    public void CreateOutfit_WithEmptyItems_ShouldThrowException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var items = Array.Empty<ClothingItem>();

        // Act
        Action act = () => _sut.CreateOutfit(items, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_SUITABLE_ITEMS");
    }

    [Fact]
    public void CreateOutfit_ShouldIgnoreInactiveItems()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var inactiveTop = ClothingItem.Create(Guid.NewGuid(), "舊T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        inactiveTop.Deactivate();  // 停用

        var activeTop = ClothingItem.Create(Guid.NewGuid(), "新T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.Black);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);

        var items = new[] { inactiveTop, activeTop, bottom };

        // Act
        var result = _sut.CreateOutfit(items, weather, occasion);

        // Assert
        result.Top.Should().Be(activeTop);  // 應該選擇啟用的衣物
        result.Top.Should().NotBe(inactiveTop);
    }

    [Fact]
    public void CreateOutfit_WithOnlyInactiveItems_ShouldThrowException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);

        top.Deactivate();
        bottom.Deactivate();

        var items = new[] { top, bottom };

        // Act
        Action act = () => _sut.CreateOutfit(items, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_SUITABLE_ITEMS");
    }

    [Fact]
    public void CreateOutfit_WithOnlyOuterwear_ShouldThrowException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(15));
        var occasion = Occasion.Casual;

        var jacket = ClothingItem.Create(Guid.NewGuid(), "夾克", ClothingCategory.Outerwear, TemperatureRange.FromRange(10, 20), Color.Black);

        var items = new[] { jacket };  // 只有外套

        // Act
        Action act = () => _sut.CreateOutfit(items, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("NO_AVAILABLE_TOP");
    }

    #endregion

    #region Null 參數測試

    [Fact]
    public void CreateOutfit_WithNullItems_ShouldThrowArgumentNullException()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => _sut.CreateOutfit(null, weather, occasion);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("availableItems");
    }

    [Fact]
    public void CreateOutfit_WithNullWeather_ShouldThrowArgumentNullException()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var items = new[] { top };
        var occasion = Occasion.Casual;

        // Act
        Action act = () => _sut.CreateOutfit(items, null, occasion);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("weather");
    }

    #endregion
}
