using Domain.Enums;

namespace Application.UseCases.AddClothingItem;

/// <summary>
/// 新增衣物結果
/// </summary>
public record AddClothingItemResult
{
    /// <summary>
    /// 衣物 ID
    /// </summary>
    public Guid ClothingItemId { get; init; }

    /// <summary>
    /// 衣物名稱
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// 衣物類別
    /// </summary>
    public ClothingCategory Category { get; init; }

    /// <summary>
    /// 適合溫度最低值（°C）
    /// </summary>
    public int MinTemperature { get; init; }

    /// <summary>
    /// 適合溫度最高值（°C）
    /// </summary>
    public int MaxTemperature { get; init; }

    /// <summary>
    /// 主要顏色（十六進位格式）
    /// </summary>
    public string PrimaryColorHex { get; init; }

    public AddClothingItemResult(
        Guid clothingItemId,
        string name,
        ClothingCategory category,
        int minTemperature,
        int maxTemperature,
        string primaryColorHex)
    {
        ClothingItemId = clothingItemId;
        Name = name;
        Category = category;
        MinTemperature = minTemperature;
        MaxTemperature = maxTemperature;
        PrimaryColorHex = primaryColorHex;
    }

    /// <summary>
    /// 從 Domain Entity 建立 DTO
    /// </summary>
    public static AddClothingItemResult FromDomain(Domain.Entities.ClothingItem item)
    {
        return new AddClothingItemResult(
            item.Id,
            item.Name,
            item.Category,
            item.SuitableTemperature.MinCelsius,
            item.SuitableTemperature.MaxCelsius,
            item.PrimaryColor.HexCode
        );
    }
}
