using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.Entities;

/// <summary>
/// Outfit Entity 測試
/// </summary>
public class OutfitTests
{
    #region 建立測試 - Create 工廠方法

    [Fact]
    public void Create_ValidInputs_ShouldCreateOutfitWithCorrectProperties()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "牛仔褲", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        var outfit = Outfit.Create(top, bottom, weather, occasion);

        // Assert
        outfit.Should().NotBeNull();
        outfit.Id.Should().NotBe(Guid.Empty);  // Entity 特性：有唯一 ID
        outfit.Top.Should().Be(top);
        outfit.Bottom.Should().Be(bottom);
        outfit.Weather.Should().Be(weather);
        outfit.Occasion.Should().Be(occasion);
    }

    [Fact]
    public void Create_FormalOccasion_ShouldCreateOutfit()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "襯衫", ClothingCategory.Top, TemperatureRange.FromRange(15, 25), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "西裝褲", ClothingCategory.Bottom, TemperatureRange.FromRange(15, 25), Color.Black);
        var weather = Weather.Create(Temperature.FromCelsius(20));
        var occasion = Occasion.Formal;

        // Act
        var outfit = Outfit.Create(top, bottom, weather, occasion);

        // Assert
        outfit.Occasion.Should().Be(Occasion.Formal);
    }

    #endregion

    #region 建立測試 - 業務規則驗證

    [Fact]
    public void Create_NullTop_ShouldThrowDomainException()
    {
        // Arrange
        ClothingItem nullTop = null;
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(nullTop, bottom, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_TOP_NULL");
    }

    [Fact]
    public void Create_NullBottom_ShouldThrowDomainException()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        ClothingItem nullBottom = null;
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(top, nullBottom, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_BOTTOM_NULL");
    }

    [Fact]
    public void Create_NullWeather_ShouldThrowDomainException()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        Weather nullWeather = null;
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(top, bottom, nullWeather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_WEATHER_NULL");
    }

    #endregion

    #region 建立測試 - 類別驗證

    [Fact]
    public void Create_TopIsNotTopCategory_ShouldThrowDomainException()
    {
        // Arrange
        var invalidTop = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子2", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Black);
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(invalidTop, bottom, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_INVALID_TOP_CATEGORY");
    }

    [Fact]
    public void Create_BottomIsNotBottomCategory_ShouldThrowDomainException()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var invalidBottom = ClothingItem.Create(Guid.NewGuid(), "T恤2", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.Black);
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(top, invalidBottom, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_INVALID_BOTTOM_CATEGORY");
    }

    [Fact]
    public void Create_TopIsOuterwear_ShouldThrowDomainException()
    {
        // Arrange
        var outerwear = ClothingItem.Create(Guid.NewGuid(), "夾克", ClothingCategory.Outerwear, TemperatureRange.FromRange(10, 20), Color.Black);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var weather = Weather.Create(Temperature.FromCelsius(15));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(outerwear, bottom, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_INVALID_TOP_CATEGORY");
    }

    [Fact]
    public void Create_BottomIsOuterwear_ShouldThrowDomainException()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var outerwear = ClothingItem.Create(Guid.NewGuid(), "大衣", ClothingCategory.Outerwear, TemperatureRange.FromRange(5, 15), Color.Black);
        var weather = Weather.Create(Temperature.FromCelsius(10));
        var occasion = Occasion.Casual;

        // Act
        Action act = () => Outfit.Create(top, outerwear, weather, occasion);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("OUTFIT_INVALID_BOTTOM_CATEGORY");
    }

    #endregion

    #region Entity 特性測試

    [Fact]
    public void Create_MultipleOutfits_ShouldHaveUniqueIds()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var weather = Weather.Create(Temperature.FromCelsius(25));
        var occasion = Occasion.Casual;

        // Act
        var outfit1 = Outfit.Create(top, bottom, weather, occasion);
        var outfit2 = Outfit.Create(top, bottom, weather, occasion);

        // Assert
        outfit1.Id.Should().NotBe(outfit2.Id);
        outfit1.Should().NotBe(outfit2);  // Entity 相等性基於 ID
    }

    [Fact]
    public void Create_SameComponentsDifferentOutfits_ShouldBeDistinctEntities()
    {
        // Arrange
        var top = ClothingItem.Create(Guid.NewGuid(), "T恤", ClothingCategory.Top, TemperatureRange.FromRange(20, 30), Color.White);
        var bottom = ClothingItem.Create(Guid.NewGuid(), "褲子", ClothingCategory.Bottom, TemperatureRange.FromRange(20, 30), Color.Blue);
        var weather = Weather.Create(Temperature.FromCelsius(25));

        // Act
        var casualOutfit = Outfit.Create(top, bottom, weather, Occasion.Casual);
        var formalOutfit = Outfit.Create(top, bottom, weather, Occasion.Formal);

        // Assert
        casualOutfit.Id.Should().NotBe(formalOutfit.Id);
        casualOutfit.Occasion.Should().NotBe(formalOutfit.Occasion);
    }

    #endregion
}
