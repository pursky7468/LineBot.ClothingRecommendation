using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// 穿搭組合實體
/// 代表一套完整的穿搭推薦
/// </summary>
public class Outfit
{
    // 識別性
    public Guid Id { get; private set; }

    // 組成部分
    public ClothingItem Top { get; private set; }
    public ClothingItem Bottom { get; private set; }

    // 推薦時的環境資訊
    public Weather Weather { get; private set; }
    public Occasion Occasion { get; private set; }

    // 私有建構函數
    private Outfit() { }

    /// <summary>
    /// 創建穿搭組合
    /// </summary>
    public static Outfit Create(
        ClothingItem top,
        ClothingItem bottom,
        Weather weather,
        Occasion occasion)
    {
        // 業務規則驗證
        if (top == null)
            throw new DomainException("上衣不可為空", "OUTFIT_TOP_NULL");

        if (bottom == null)
            throw new DomainException("下著不可為空", "OUTFIT_BOTTOM_NULL");

        if (weather == null)
            throw new DomainException("天氣資訊不可為空", "OUTFIT_WEATHER_NULL");

        // 驗證類別正確性
        if (!top.Category.IsTop())
            throw new DomainException("上衣必須是 Top 類別", "OUTFIT_INVALID_TOP_CATEGORY");

        if (!bottom.Category.IsBottom())
            throw new DomainException("下著必須是 Bottom 類別", "OUTFIT_INVALID_BOTTOM_CATEGORY");

        return new Outfit
        {
            Id = Guid.NewGuid(),
            Top = top,
            Bottom = bottom,
            Weather = weather,
            Occasion = occasion
        };
    }
}
