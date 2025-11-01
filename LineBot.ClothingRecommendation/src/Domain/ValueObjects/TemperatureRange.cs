using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects;

/// <summary>
/// 溫度範圍值物件
/// 用於表示適合穿著特定衣物的溫度區間
/// </summary>
public class TemperatureRange : ValueObject
{
    // 屬性：最低溫度（攝氏）
    public int MinCelsius { get; }

    // 屬性：最高溫度（攝氏）
    public int MaxCelsius { get; }

    // 私有建構函數：防止外部直接 new
    private TemperatureRange(int minCelsius, int maxCelsius)
    {
        MinCelsius = minCelsius;
        MaxCelsius = maxCelsius;
    }

    // 工廠方法：建立溫度範圍
    public static TemperatureRange FromRange(int minCelsius, int maxCelsius)
    {
        // 業務規則 1：最低溫度不可低於絕對零度
        if (minCelsius < -273)
        {
            throw new DomainException(
                $"最低溫度不可低於絕對零度（-273°C），您輸入的是 {minCelsius}°C",
                "INVALID_MIN_TEMPERATURE");
        }

        // 業務規則 2：最高溫度不可低於絕對零度
        if (maxCelsius < -273)
        {
            throw new DomainException(
                $"最高溫度不可低於絕對零度（-273°C），您輸入的是 {maxCelsius}°C",
                "INVALID_MAX_TEMPERATURE");
        }

        // 業務規則 3：最低溫度必須小於最高溫度
        if (minCelsius > maxCelsius)
        {
            throw new DomainException(
                $"最低溫度（{minCelsius}°C）不可高於最高溫度（{maxCelsius}°C）",
                "INVALID_TEMPERATURE_RANGE");
        }

        return new TemperatureRange(minCelsius, maxCelsius);
    }

    // 實作相等性比較（繼承自 ValueObject）
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return MinCelsius;
        yield return MaxCelsius;
    }
    /// <summary>
    /// 判斷指定溫度是否在此範圍內
    /// </summary>
    /// <param name="temperature">要檢查的溫度</param>
    /// <returns>true 表示在範圍內；false 表示超出範圍</returns>
    public bool Contains(Temperature temperature)
    {
        // 業務邏輯：溫度必須 >= Min 且 <= Max
        return temperature.Celsius >= MinCelsius
            && temperature.Celsius <= MaxCelsius;
    }
}