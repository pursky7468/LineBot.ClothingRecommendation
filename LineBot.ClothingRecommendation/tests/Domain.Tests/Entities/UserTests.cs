using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace Domain.Tests.Entities;

/// <summary>
/// User Entity 測試
/// 學習目標：理解 Aggregate Root 的測試方式
/// </summary>
public class UserTests
{
    #region 建立測試 - Create 工廠方法

    [Fact]
    public void Create_ValidInput_ShouldCreateInstanceWithCorrectProperties()
    {
        // Arrange
        var lineUserId = "U1234567890abcdef1234567890abcdef";  // LINE User ID 格式
        var displayName = "測試用戶";
        var location = "台北市";

        // Act
        var user = User.Create(lineUserId, displayName, location);

        // Assert
        user.Should().NotBeNull();
        user.Id.Should().NotBe(Guid.Empty);  // Entity 特性：有唯一 ID
        user.LineUserId.Should().Be(lineUserId);
        user.DisplayName.Should().Be(displayName);
        user.Location.Should().Be(location);
        
        // User 特有：時間戳記
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region 建立測試 - 業務規則驗證

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_InvalidLineUserId_ShouldThrowDomainException(string invalidLineUserId)
    {
        // Arrange
        var displayName = "測試用戶";
        var location = "台北市";

        // Act
        Action act = () => User.Create(invalidLineUserId, displayName, location);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_LINE_USER_ID");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_InvalidDisplayName_ShouldThrowDomainException(string invalidDisplayName)
    {
        // Arrange
        var lineUserId = "U1234567890abcdef";
        var location = "台北市";

        // Act
        Action act = () => User.Create(lineUserId, invalidDisplayName, location);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_DISPLAY_NAME");
    }

    #endregion

    #region 業務邏輯測試 - UpdateDisplayName

    [Fact]
    public void UpdateDisplayName_ValidName_ShouldUpdateSuccessfully()
    {
        // Arrange
        var user = User.Create("U1234567890", "原始名稱", "台北市");
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10);  // 確保時間有差異
        var newName = "新名稱";

        // Act
        user.UpdateDisplayName(newName);

        // Assert
        user.DisplayName.Should().Be(newName);
        user.UpdatedAt.Should().BeAfter(originalUpdatedAt);  // 時間戳記應該更新
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDisplayName_InvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Arrange
        var user = User.Create("U1234567890", "原始名稱", "台北市");

        // Act
        Action act = () => user.UpdateDisplayName(invalidName);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_DISPLAY_NAME");
    }

    #endregion

    #region 業務邏輯測試 - UpdateLocation

    [Fact]
    public void UpdateLocation_ValidLocation_ShouldUpdateSuccessfully()
    {
        // Arrange
        var user = User.Create("U1234567890", "測試用戶", "台北市");
        var newLocation = "高雄市";

        // Act
        user.UpdateLocation(newLocation);

        // Assert
        user.Location.Should().Be(newLocation);
    }

    [Fact]
    public void UpdateLocation_UpdatesTimestamp_ShouldUpdateUpdatedAt()
    {
        // Arrange
        var user = User.Create("U1234567890", "測試用戶", "台北市");
        var originalUpdatedAt = user.UpdatedAt;
        Thread.Sleep(10);  // 確保時間有差異

        // Act
        user.UpdateLocation("新竹市");

        // Assert
        user.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    #endregion
}
