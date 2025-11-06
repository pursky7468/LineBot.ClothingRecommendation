using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.ValueObjects;

/// <summary>
/// Weather Value Object 測試
/// </summary>
public class WeatherTests
{
    #region 建立測試 - Create 工廠方法

    [Fact]
    public void Create_ValidTemperature_ShouldCreateWeather()
    {
        // Arrange
        var temperature = Temperature.FromCelsius(25);

        // Act
        var weather = Weather.Create(temperature);

        // Assert
        weather.Should().NotBeNull();
        weather.Temperature.Should().Be(temperature);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(35)]
    [InlineData(-273)]  // 絕對零度
    public void Create_VariousValidTemperatures_ShouldSucceed(int celsius)
    {
        // Arrange
        var temperature = Temperature.FromCelsius(celsius);

        // Act
        var weather = Weather.Create(temperature);

        // Assert
        weather.Should().NotBeNull();
        weather.Temperature.Celsius.Should().Be(celsius);
    }

    #endregion

    #region 建立測試 - 驗證規則

    [Fact]
    public void Create_NullTemperature_ShouldThrowDomainException()
    {
        // Arrange
        Temperature nullTemperature = null;

        // Act
        Action act = () => Weather.Create(nullTemperature);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("WEATHER_TEMPERATURE_NULL");
    }

    #endregion

    #region 相等性測試

    [Fact]
    public void Equals_SameTemperature_ShouldBeEqual()
    {
        // Arrange
        var temp = Temperature.FromCelsius(25);
        var weather1 = Weather.Create(temp);
        var weather2 = Weather.Create(temp);

        // Act & Assert
        weather1.Should().Be(weather2);
        (weather1 == weather2).Should().BeTrue();
    }

    [Fact]
    public void Equals_EqualTemperatures_ShouldBeEqual()
    {
        // Arrange
        var temp1 = Temperature.FromCelsius(25);
        var temp2 = Temperature.FromCelsius(25);
        var weather1 = Weather.Create(temp1);
        var weather2 = Weather.Create(temp2);

        // Act & Assert
        weather1.Should().Be(weather2);
        (weather1 == weather2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentTemperatures_ShouldNotBeEqual()
    {
        // Arrange
        var temp1 = Temperature.FromCelsius(25);
        var temp2 = Temperature.FromCelsius(15);
        var weather1 = Weather.Create(temp1);
        var weather2 = Weather.Create(temp2);

        // Act & Assert
        weather1.Should().NotBe(weather2);
        (weather1 != weather2).Should().BeTrue();
    }

    [Fact]
    public void Equals_CompareWithNull_ShouldNotBeEqual()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));

        // Act & Assert
        weather.Should().NotBe(null);
        (weather == null).Should().BeFalse();
    }

    #endregion

    #region HashCode 測試

    [Fact]
    public void GetHashCode_EqualWeathers_ShouldHaveSameHashCode()
    {
        // Arrange
        var temp1 = Temperature.FromCelsius(25);
        var temp2 = Temperature.FromCelsius(25);
        var weather1 = Weather.Create(temp1);
        var weather2 = Weather.Create(temp2);

        // Act
        var hash1 = weather1.GetHashCode();
        var hash2 = weather2.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void GetHashCode_CalledMultipleTimes_ShouldReturnSameValue()
    {
        // Arrange
        var weather = Weather.Create(Temperature.FromCelsius(25));

        // Act
        var hash1 = weather.GetHashCode();
        var hash2 = weather.GetHashCode();
        var hash3 = weather.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
        hash2.Should().Be(hash3);
    }

    [Fact]
    public void GetHashCode_DifferentWeathers_ShouldHaveDifferentHashCodes()
    {
        // Arrange
        var weather1 = Weather.Create(Temperature.FromCelsius(25));
        var weather2 = Weather.Create(Temperature.FromCelsius(15));

        // Act
        var hash1 = weather1.GetHashCode();
        var hash2 = weather2.GetHashCode();

        // Assert
        hash1.Should().NotBe(hash2);
    }

    #endregion
}
