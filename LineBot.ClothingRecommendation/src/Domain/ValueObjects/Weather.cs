using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects;

/// <summary>
/// 天氣值物件
/// </summary>
public class Weather : ValueObject
{
    /// <summary>
    /// 當前溫度
    /// </summary>
    public Temperature Temperature { get; }

    private Weather(Temperature temperature)
    {
        Temperature = temperature;
    }

    /// <summary>
    /// 創建天氣物件
    /// </summary>
    /// <param name="temperature">溫度</param>
    public static Weather Create(Temperature temperature)
    {
        if (temperature == null)
            throw new DomainException("溫度不可為空", "WEATHER_TEMPERATURE_NULL");

        return new Weather(temperature);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Temperature;
    }
}
