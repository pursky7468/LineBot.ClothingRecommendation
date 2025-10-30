using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects;

public class Temperature : ValueObject
{
    // 重構 1：移除 setter，變成不可變
    public int Celsius { get; }

    // 重構 2：加入私有建構函數
    private Temperature(int celsius)
    {
        if (celsius < -273)
        {
            throw new DomainException(
                $"溫度不可低於絕對零度（-273°C），您輸入的是 {celsius}°C",
                "INVALID_TEMPERATURE");
        }

        Celsius = celsius;
    }

    // 重構 3：工廠方法改用建構函數
    public static Temperature FromCelsius(int celsius)
    {
        return new Temperature(celsius);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Celsius;  // ← 加入這行
    }
}
