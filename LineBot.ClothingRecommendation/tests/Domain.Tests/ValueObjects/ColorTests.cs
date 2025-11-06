using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.ValueObjects;

/// <summary>
/// Color Value Object 測試
/// </summary>
public class ColorTests
{
    #region 建立測試 - FromHex 工廠方法

    [Theory]
    [InlineData("#FFFFFF")]  // 白色
    [InlineData("#000000")]  // 黑色
    [InlineData("#FF5733")]  // 橘色
    [InlineData("#00FF00")]  // 綠色
    [InlineData("#0000FF")]  // 藍色
    public void FromHex_ValidHexCode_ShouldCreateColorWithUpperCase(string hexCode)
    {
        // Act
        var color = Color.FromHex(hexCode);

        // Assert
        color.Should().NotBeNull();
        color.HexCode.Should().Be(hexCode.ToUpper());
    }

    [Theory]
    [InlineData("#ffffff")]  // 小寫
    [InlineData("#FfFfFf")]  // 混合
    [InlineData("#aaBBcc")]  // 混合
    public void FromHex_LowercaseHexCode_ShouldConvertToUpperCase(string hexCode)
    {
        // Act
        var color = Color.FromHex(hexCode);

        // Assert
        color.HexCode.Should().Be(hexCode.ToUpper());
    }

    #endregion

    #region 建立測試 - 驗證規則

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FromHex_NullOrEmptyOrWhitespace_ShouldThrowDomainException(string invalidHexCode)
    {
        // Act
        Action act = () => Color.FromHex(invalidHexCode);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("COLOR_EMPTY");
    }

    [Theory]
    [InlineData("FFFFFF")]   // 缺少 #
    [InlineData("FF5733")]   // 缺少 #
    [InlineData("#FFF")]     // 太短（只有 3 個字元）
    [InlineData("#FFFFFFF")] // 太長（7 個字元）
    [InlineData("#FF")]      // 太短
    [InlineData("#")]        // 只有 #
    public void FromHex_InvalidFormat_ShouldThrowDomainException(string invalidHexCode)
    {
        // Act
        Action act = () => Color.FromHex(invalidHexCode);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("COLOR_INVALID_FORMAT");
    }

    [Theory]
    [InlineData("#GGGGGG")]  // G 不是有效的十六進位字元
    [InlineData("#ZZZZZZ")]  // Z 不是有效的十六進位字元
    [InlineData("#FF57XY")]  // X, Y 不是有效的十六進位字元
    [InlineData("#12 456")]  // 包含空格
    [InlineData("#12-456")]  // 包含特殊字元
    public void FromHex_InvalidCharacters_ShouldThrowDomainException(string invalidHexCode)
    {
        // Act
        Action act = () => Color.FromHex(invalidHexCode);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("COLOR_INVALID_CHARACTERS");
    }

    #endregion

    #region 預定義顏色測試

    [Fact]
    public void White_ShouldReturnWhiteColor()
    {
        // Act
        var white = Color.White;

        // Assert
        white.HexCode.Should().Be("#FFFFFF");
    }

    [Fact]
    public void Black_ShouldReturnBlackColor()
    {
        // Act
        var black = Color.Black;

        // Assert
        black.HexCode.Should().Be("#000000");
    }

    [Fact]
    public void Blue_ShouldReturnBlueColor()
    {
        // Act
        var blue = Color.Blue;

        // Assert
        blue.HexCode.Should().Be("#0000FF");
    }

    [Fact]
    public void Red_ShouldReturnRedColor()
    {
        // Act
        var red = Color.Red;

        // Assert
        red.HexCode.Should().Be("#FF0000");
    }

    #endregion

    #region 相等性測試

    [Fact]
    public void Equals_SameHexCode_ShouldBeEqual()
    {
        // Arrange
        var color1 = Color.FromHex("#FF5733");
        var color2 = Color.FromHex("#FF5733");

        // Act & Assert
        color1.Should().Be(color2);
        (color1 == color2).Should().BeTrue();
    }

    [Fact]
    public void Equals_SameHexCodeDifferentCase_ShouldBeEqual()
    {
        // Arrange
        var color1 = Color.FromHex("#FF5733");
        var color2 = Color.FromHex("#ff5733");

        // Act & Assert
        color1.Should().Be(color2);
        (color1 == color2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentHexCode_ShouldNotBeEqual()
    {
        // Arrange
        var color1 = Color.FromHex("#FF5733");
        var color2 = Color.FromHex("#00FF00");

        // Act & Assert
        color1.Should().NotBe(color2);
        (color1 != color2).Should().BeTrue();
    }

    [Fact]
    public void Equals_CompareWithNull_ShouldNotBeEqual()
    {
        // Arrange
        var color = Color.FromHex("#FF5733");

        // Act & Assert
        color.Should().NotBe(null);
        (color == null).Should().BeFalse();
    }

    [Fact]
    public void Equals_PredefinedColors_ShouldWorkCorrectly()
    {
        // Arrange
        var white1 = Color.White;
        var white2 = Color.FromHex("#FFFFFF");

        // Act & Assert
        white1.Should().Be(white2);
    }

    #endregion

    #region HashCode 測試

    [Fact]
    public void GetHashCode_EqualColors_ShouldHaveSameHashCode()
    {
        // Arrange
        var color1 = Color.FromHex("#FF5733");
        var color2 = Color.FromHex("#FF5733");

        // Act
        var hash1 = color1.GetHashCode();
        var hash2 = color2.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void GetHashCode_CalledMultipleTimes_ShouldReturnSameValue()
    {
        // Arrange
        var color = Color.FromHex("#FF5733");

        // Act
        var hash1 = color.GetHashCode();
        var hash2 = color.GetHashCode();
        var hash3 = color.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
        hash2.Should().Be(hash3);
    }

    [Fact]
    public void GetHashCode_DifferentColors_ShouldHaveDifferentHashCodes()
    {
        // Arrange
        var color1 = Color.FromHex("#FF5733");
        var color2 = Color.FromHex("#00FF00");

        // Act
        var hash1 = color1.GetHashCode();
        var hash2 = color2.GetHashCode();

        // Assert
        hash1.Should().NotBe(hash2);
    }

    #endregion
}
