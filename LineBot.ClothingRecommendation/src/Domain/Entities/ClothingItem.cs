using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// 衣物品項實體（聚合根）
/// 代表衣櫃中的一件具體衣物
/// </summary>
public class ClothingItem
{
    // 識別性（Entity 核心特徵）
    public Guid Id { get; private set; }

    // 所有權關聯
    public Guid OwnerId { get; private set; }

    // 基本屬性
    public string Name { get; private set; }
    public ClothingCategory Category { get; private set; }

    // 組合 Value Objects
    public TemperatureRange SuitableTemperature { get; private set; }
    public Color PrimaryColor { get; private set; }

    // 狀態
    public bool IsActive { get; private set; }

    // 私有建構函數（防止外部直接 new）
    private ClothingItem() { }

    // 工廠方法（唯一的建立入口）
    public static ClothingItem Create(
        Guid ownerId,
        string name,
        ClothingCategory category,
        TemperatureRange suitableTemperature,
        Color primaryColor)
    {
        // 業務規則驗證
        if (ownerId == Guid.Empty)
        {
            throw new DomainException(
                "擁有者 ID 不可為空",
                "INVALID_OWNER_ID");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException(
                "衣物名稱不可為空",
                "INVALID_CLOTHING_NAME");
        }

        if (suitableTemperature == null)
        {
            throw new DomainException(
                "溫度範圍不可為空",
                "INVALID_TEMPERATURE_RANGE");
        }

        if (primaryColor == null)
        {
            throw new DomainException(
                "顏色不可為空",
                "INVALID_COLOR");
        }
        // 建立實例並設定屬性
        return new ClothingItem
        {
            Id = Guid.NewGuid(),  // ← 產生唯一 ID
            OwnerId = ownerId,
            Name = name,
            Category = category,
            SuitableTemperature = suitableTemperature,
            PrimaryColor = primaryColor,
            IsActive = true  // ← 預設啟用
        };
    }

    // 業務方法 1：判斷是否適合當前溫度
    public bool IsSuitableFor(Temperature currentTemperature)
    {
        if (currentTemperature == null)
            throw new ArgumentNullException(nameof(currentTemperature));

        return IsActive && SuitableTemperature.Contains(currentTemperature);
    }

    // 業務方法 2：停用衣物
    public void Deactivate()
    {
        IsActive = false;
    }
}