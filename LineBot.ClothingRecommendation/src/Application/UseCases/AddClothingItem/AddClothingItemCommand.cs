using Domain.Enums;
using MediatR;

namespace Application.UseCases.AddClothingItem;

/// <summary>
/// 新增衣物 Command
/// 架構師說明：
/// - 使用者透過 LINE Bot 新增衣物到個人衣櫃
/// - 需要提供衣物名稱、類別、適合溫度範圍、主要顏色
/// - LineUserId 用於識別衣物擁有者
/// </summary>
public record AddClothingItemCommand : IRequest<AddClothingItemResult>
{
    /// <summary>
    /// LINE 使用者 ID（必填）
    /// </summary>
    public string LineUserId { get; init; }

    /// <summary>
    /// 衣物名稱（必填）
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// 衣物類別（必填）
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
    /// 主要顏色（十六進位格式，例如：#FF0000）
    /// </summary>
    public string PrimaryColorHex { get; init; }

    public AddClothingItemCommand(
        string lineUserId,
        string name,
        ClothingCategory category,
        int minTemperature,
        int maxTemperature,
        string primaryColorHex)
    {
        LineUserId = lineUserId;
        Name = name;
        Category = category;
        MinTemperature = minTemperature;
        MaxTemperature = maxTemperature;
        PrimaryColorHex = primaryColorHex;
    }
}
