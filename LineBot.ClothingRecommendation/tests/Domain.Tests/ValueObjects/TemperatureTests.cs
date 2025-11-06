using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;

namespace Domain.Tests.ValueObjects;

public class TemperatureTests
{
    [Fact]
    public void FromCelsius_ShouldCreateInstance()
    {
        // Arrange & Act
        var temperature = Temperature.FromCelsius(25);

        // Assert
        temperature.Should().NotBeNull();
    }
    [Fact]
    public void FromCelsius_ShouldStoreCelsiusValue()
    {
        // Arrange & Act
        var temperature = Temperature.FromCelsius(25);

        // Assert
        temperature.Celsius.Should().Be(25);  // ← 要求有 Celsius 屬性
    }
    // 新增：第三個測試 - 驗證業務規則
    [Theory]
    [InlineData(-274)]       // 低於絕對零度
    [InlineData(-300)]       // 遠低於絕對零度
    [InlineData(int.MinValue)]  // 極端值
    public void FromCelsius_BelowAbsoluteZero_ShouldThrowDomainException(int invalidCelsius)
    {
        // Act
        Action act = () => Temperature.FromCelsius(invalidCelsius);

        // Assert
        act.Should().Throw<DomainException>()
            .Which.ErrorCode.Should().Be("INVALID_TEMPERATURE");
    }

    [Theory]
    [InlineData(-273)]  // 絕對零度邊界（應該成功）
    [InlineData(-272)]  // 高於絕對零度
    [InlineData(0)]     // 冰點
    [InlineData(100)]   // 沸點
    [InlineData(50)]    // 一般溫度
    public void FromCelsius_AtOrAboveAbsoluteZero_ShouldSucceed(int validCelsius)
    {
        // Act
        var temperature = Temperature.FromCelsius(validCelsius);

        // Assert
        temperature.Celsius.Should().Be(validCelsius);
    }
    [Fact]
    public void Equals_SameTemperature_ShouldBeEqual()
    {
        // Arrange
        var temp1 = Temperature.FromCelsius(25);
        var temp2 = Temperature.FromCelsius(25);

        // Act & Assert
        temp1.Should().Be(temp2);  // 使用 FluentAssertions 的相等性比較
        (temp1 == temp2).Should().BeTrue();  // 使用 == 運算子
    }
    [Fact]
    public void OperatorNotEquals_DifferentTemperature_ShouldReturnTrue()
    {
        var temp1 = Temperature.FromCelsius(25);
        var temp2 = Temperature.FromCelsius(30);
        (temp1 != temp2).Should().BeTrue();
    }
}
/*
 /// <summary>
/// Value Object 測試模板
/// 使用這個模板確保測試完整性
/// </summary>
public class [ValueObjectName]Tests
{
    #region 建立測試（Creation Tests）
    
    [Theory]
    [InlineData(...)]  // 有效值 1
    [InlineData(...)]  // 有效值 2
    public void Create_ValidInput_ShouldSucceed(...)
    {
        // AAA pattern
    }
    
    [Theory]
    [InlineData(...)]  // 無效值 1
    [InlineData(...)]  // 無效值 2
    public void Create_InvalidInput_ShouldThrowException(...)
    {
        // AAA pattern
    }
    
    [Theory]
    [InlineData(...)]  // 邊界值測試
    public void Create_BoundaryValues_ShouldBehaveCorrectly(...)
    {
        // AAA pattern
    }
    
    #endregion
    
    #region 相等性測試（Equality Tests）
    
    [Fact]
    public void Equals_SameValue_ShouldReturnTrue() { }
    
    [Fact]
    public void Equals_DifferentValue_ShouldReturnFalse() { }
    
    [Fact]
    public void Equals_CompareWithNull_ShouldReturnFalse() { }
    
    [Fact]
    public void OperatorEquals_BothNull_ShouldReturnTrue() { }
    
    [Fact]
    public void Equals_ShouldBeSymmetric() // a==b 則 b==a
    {
        var a = ...;
        var b = ...;
        a.Equals(b).Should().Be(b.Equals(a));
    }
    
    #endregion
    
    #region HashCode 測試（HashCode Tests）
    
    [Fact]
    public void GetHashCode_EqualObjects_ShouldReturnSameHashCode() { }
    
    [Fact]
    public void GetHashCode_ShouldBeStable() { }
    
    #endregion
    
    #region 不可變性測試（Immutability Tests）
    
    [Fact]
    public void Properties_ShouldNotHavePublicSetters() { }
    
    #endregion
    
    #region 業務邏輯測試（Business Logic Tests）
    
    // 根據具體業務邏輯添加
    
    #endregion
}
```

---

## 💡 如何避免測試漏洞？

### 實務建議

#### 1. **使用 Checklist**

每次寫完一個類別，對照檢查清單：
```
□ 正向測試
□ 負向測試
□ 邊界測試
□ Null 測試
□ 相等性測試（正反兩面）
□ HashCode 一致性測試
*/