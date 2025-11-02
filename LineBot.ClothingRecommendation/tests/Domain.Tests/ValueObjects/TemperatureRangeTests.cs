using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.ValueObjects;

public class TemperatureRangeTests
{
    #region 建立測試 - 業務規則驗證
    [Fact]
    public void FromRange_ValidRange_ShouldCreateInstance()
    {
        // Arrange
        int minCelsius = 10;
        int maxCelsius = 30;

        // Act
        var temperatureRange = TemperatureRange.FromRange(minCelsius, maxCelsius);

        // Assert
        temperatureRange.Should().NotBeNull();
        temperatureRange.MinCelsius.Should().Be(10);
        temperatureRange.MaxCelsius.Should().Be(30);
    }
    [Fact]
    public void FromRange_MinBelowAbsoluteZero_ShouldThrowDomainException()
    {
        // Arrange
        int invalidMin = -300;
        int validMax = 20;

        // Act
        Action act = () => TemperatureRange.FromRange(invalidMin, validMax);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_MIN_TEMPERATURE");
    }

    [Fact]
    public void FromRange_MaxBelowAbsoluteZero_ShouldThrowDomainException()
    {
        // Arrange
        int validMin = 10;
        int invalidMax = -300;

        // Act
        Action act = () => TemperatureRange.FromRange(validMin, invalidMax);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_MAX_TEMPERATURE");
    }

    [Fact]
    public void FromRange_MinGreaterThanMax_ShouldThrowDomainException()
    {
        // Arrange
        int min = 30;
        int max = 10;

        // Act
        Action act = () => TemperatureRange.FromRange(min, max);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_TEMPERATURE_RANGE");
    }
    [Fact]
    public void FromRange_MinEqualsMax_ShouldSucceed()
    {
        // Arrange
        int temperature = 25;

        // Act
        var range = TemperatureRange.FromRange(temperature, temperature);

        // Assert
        range.Should().NotBeNull();
        range.MinCelsius.Should().Be(25);
        range.MaxCelsius.Should().Be(25);
    }
    #endregion
    #region 相等性測試 - Value Object 核心特性

    [Fact]
    public void Equals_SameValues_ShouldBeEqual()
    {
        // Arrange
        var range1 = TemperatureRange.FromRange(10, 30);
        var range2 = TemperatureRange.FromRange(10, 30);

        // Act & Assert
        range1.Should().Be(range2);  // FluentAssertions
        (range1 == range2).Should().BeTrue();  // == 運算子
        range1.Equals(range2).Should().BeTrue();  // Equals 方法
    }
    [Fact]
    public void Equals_DifferentMinValues_ShouldNotBeEqual()
    {
        // Arrange
        var range1 = TemperatureRange.FromRange(10, 30);
        var range2 = TemperatureRange.FromRange(15, 30);  // Min 不同

        // Act & Assert
        range1.Should().NotBe(range2);
        (range1 != range2).Should().BeTrue();
    }
    [Fact]
    public void Equals_DifferentMaxValues_ShouldNotBeEqual()
    {
        // Arrange
        var range1 = TemperatureRange.FromRange(10, 30);
        var range2 = TemperatureRange.FromRange(10, 35);  // Max 不同

        // Act & Assert
        range1.Should().NotBe(range2);
        (range1 != range2).Should().BeTrue();
    }
    [Fact]
    public void Equals_CompareWithNull_ShouldReturnFalse()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        TemperatureRange nullRange = null;

        // Act & Assert
        range.Equals(nullRange).Should().BeFalse();
        (range == nullRange).Should().BeFalse();
        (nullRange == range).Should().BeFalse();
    }

    [Fact]
    public void OperatorEquals_BothNull_ShouldReturnTrue()
    {
        // Arrange
        TemperatureRange range1 = null;
        TemperatureRange range2 = null;

        // Act & Assert
        (range1 == range2).Should().BeTrue();
    }
    #endregion
    #region HashCode 測試 - 確保一致性

    [Fact]
    public void GetHashCode_EqualObjects_ShouldReturnSameHashCode()
    {
        // Arrange
        var range1 = TemperatureRange.FromRange(10, 30);
        var range2 = TemperatureRange.FromRange(10, 30);

        // Act
        int hashCode1 = range1.GetHashCode();
        int hashCode2 = range2.GetHashCode();

        // Assert
        hashCode1.Should().Be(hashCode2);
    }

    [Fact]
    public void GetHashCode_ShouldBeStable()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);

        // Act
        int hashCode1 = range.GetHashCode();
        int hashCode2 = range.GetHashCode();
        int hashCode3 = range.GetHashCode();

        // Assert
        hashCode1.Should().Be(hashCode2);
        hashCode2.Should().Be(hashCode3);
    }

    #endregion
    #region 業務邏輯測試 - Contains 方法

    [Fact]
    public void Contains_TemperatureWithinRange_ShouldReturnTrue()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        var temperature = Temperature.FromCelsius(20);  // 在範圍內

        // Act
        bool result = range.Contains(temperature);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Contains_TemperatureBelowRange_ShouldReturnFalse()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        var temperature = Temperature.FromCelsius(5);  // 低於範圍

        // Act
        bool result = range.Contains(temperature);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Contains_TemperatureAboveRange_ShouldReturnFalse()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        var temperature = Temperature.FromCelsius(35);  // 高於範圍

        // Act
        bool result = range.Contains(temperature);

        // Assert
        result.Should().BeFalse();
    }
    [Fact]
    public void Contains_TemperatureAtMinBoundary_ShouldReturnTrue()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        var temperature = Temperature.FromCelsius(10);  // 剛好等於 Min

        // Act
        bool result = range.Contains(temperature);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Contains_TemperatureAtMaxBoundary_ShouldReturnTrue()
    {
        // Arrange
        var range = TemperatureRange.FromRange(10, 30);
        var temperature = Temperature.FromCelsius(30);  // 剛好等於 Max

        // Act
        bool result = range.Contains(temperature);

        // Assert
        result.Should().BeTrue();
    }
    #endregion
}