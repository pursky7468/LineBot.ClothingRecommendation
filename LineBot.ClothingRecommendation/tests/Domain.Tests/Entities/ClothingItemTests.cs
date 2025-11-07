using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.Entities;

/// <summary>
/// ClothingItem Entity 測試
/// </summary>
public class ClothingItemTests
{
    #region 建立測試 - Create 工廠方法

    [Fact]
    public void Create_ValidInput_ShouldCreateInstanceWithCorrectProperties()
    {
        // Arrange
        var name = "夏季T恤";
        var category = ClothingCategory.Top;
        var tempRange = TemperatureRange.FromRange(20, 35);
        var color = Color.White;

        // Act
        var ownerId = Guid.NewGuid();
        var item = ClothingItem.Create(ownerId, name, category, tempRange, color);

        // Assert
        item.Should().NotBeNull();
        item.Id.Should().NotBe(Guid.Empty);  // Entity 特性：有唯一 ID
        item.Name.Should().Be(name);
        item.Category.Should().Be(category);
        item.SuitableTemperature.Should().Be(tempRange);
        item.PrimaryColor.Should().Be(color);
        item.IsActive.Should().BeTrue();  // 預設啟用
    }

    #endregion
    #region 建立測試 - 業務規則驗證

    [Fact]
    public void Create_EmptyOwnerId_ShouldThrowDomainException()
    {
        // Arrange
        var emptyOwnerId = Guid.Empty;
        var name = "T恤";
        var category = ClothingCategory.Top;
        var tempRange = TemperatureRange.FromRange(20, 35);
        var color = Color.White;

        // Act
        Action act = () => ClothingItem.Create(emptyOwnerId, name, category, tempRange, color);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_OWNER_ID");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_InvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Arrange
        var category = ClothingCategory.Top;
        var tempRange = TemperatureRange.FromRange(20, 35);
        var color = Color.White;

        // Act
        var ownerId = Guid.NewGuid();
        Action act = () => ClothingItem.Create(ownerId, invalidName, category, tempRange, color);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_CLOTHING_NAME");
    }

    [Fact]
    public void Create_NullTemperatureRange_ShouldThrowDomainException()
    {
        // Arrange
        var name = "T恤";
        var category = ClothingCategory.Top;
        TemperatureRange nullRange = null;
        var color = Color.White;

        // Act
        var ownerId = Guid.NewGuid();
        Action act = () => ClothingItem.Create(ownerId, name, category, nullRange, color);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_TEMPERATURE_RANGE");
    }

    [Fact]
    public void Create_NullColor_ShouldThrowDomainException()
    {
        // Arrange
        var name = "T恤";
        var category = ClothingCategory.Top;
        var tempRange = TemperatureRange.FromRange(20, 35);
        Color nullColor = null;

        // Act
        var ownerId = Guid.NewGuid();
        Action act = () => ClothingItem.Create(ownerId, name, category, tempRange, nullColor);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_COLOR");
    }

    #endregion
    #region 業務邏輯測試 - IsSuitableFor

    [Fact]
    public void IsSuitableFor_TemperatureInRange_ShouldReturnTrue()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);
        var currentTemp = Temperature.FromCelsius(25);  // 在範圍內

        // Act
        bool result = shirt.IsSuitableFor(currentTemp);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsSuitableFor_TemperatureBelowRange_ShouldReturnFalse()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);
        var coldTemp = Temperature.FromCelsius(10);  // 太冷

        // Act
        bool result = shirt.IsSuitableFor(coldTemp);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsSuitableFor_TemperatureAboveRange_ShouldReturnFalse()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);
        var hotTemp = Temperature.FromCelsius(40);  // 太熱

        // Act
        bool result = shirt.IsSuitableFor(hotTemp);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsSuitableFor_ItemNotActive_ShouldReturnFalse()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);
        shirt.Deactivate();  // 停用
        var currentTemp = Temperature.FromCelsius(25);  // 溫度合適

        // Act
        bool result = shirt.IsSuitableFor(currentTemp);

        // Assert
        result.Should().BeFalse();  // 因為已停用，即使溫度合適也不推薦
    }
    [Fact]
    public void IsSuitableFor_TemperatureAtMinBoundary_ShouldReturnTrue()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "T恤", ClothingCategory.Top, tempRange, Color.White);
        var boundaryTemp = Temperature.FromCelsius(20);  // 剛好等於最小值

        // Act
        bool result = shirt.IsSuitableFor(boundaryTemp);

        // Assert
        result.Should().BeTrue();
    }
    [Fact]
    public void IsSuitableFor_TemperatureAtMaxBoundary_ShouldReturnTrue()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "T恤", ClothingCategory.Top, tempRange, Color.White);
        var boundaryTemp = Temperature.FromCelsius(35);  // 剛好等於最大值

        // Act
        bool result = shirt.IsSuitableFor(boundaryTemp);

        // Assert
        result.Should().BeTrue();
    }
    [Fact]
    public void IsSuitableFor_NullTemperature_ShouldThrowArgumentNullException()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "T恤", ClothingCategory.Top, tempRange, Color.White);
        Temperature nullTemp = null;

        // Act
        Action act = () => shirt.IsSuitableFor(nullTemp);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    #endregion
    #region 業務邏輯測試 - Deactivate

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);

        // Act
        shirt.Deactivate();

        // Assert
        shirt.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_CalledTwice_ShouldRemainInactive()
    {
        // Arrange
        var tempRange = TemperatureRange.FromRange(20, 35);
        var ownerId = Guid.NewGuid();
        var shirt = ClothingItem.Create(ownerId, "夏季T恤", ClothingCategory.Top, tempRange, Color.White);

        // Act
        shirt.Deactivate();
        shirt.Deactivate();  // 第二次呼叫

        // Assert
        shirt.IsActive.Should().BeFalse();  // 仍然是 false（冪等性）
    }

    #endregion
}