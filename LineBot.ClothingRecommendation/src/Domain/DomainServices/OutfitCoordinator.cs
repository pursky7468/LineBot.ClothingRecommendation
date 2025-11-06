using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.DomainServices;

/// <summary>
/// 穿搭協調器（領域服務）
/// 負責根據天氣和場合組合合適的穿搭
/// 無狀態服務，可註冊為 Singleton
/// </summary>
public class OutfitCoordinator
{
    /// <summary>
    /// 創建穿搭推薦
    /// </summary>
    /// <param name="availableItems">可用的衣物清單</param>
    /// <param name="weather">當前天氣</param>
    /// <param name="occasion">場合</param>
    /// <returns>穿搭組合</returns>
    public Outfit CreateOutfit(
        IEnumerable<ClothingItem> availableItems,
        Weather weather,
        Occasion occasion)
    {
        if (availableItems == null)
            throw new ArgumentNullException(nameof(availableItems));

        if (weather == null)
            throw new ArgumentNullException(nameof(weather));

        var itemsList = availableItems.ToList();

        // 步驟 1：過濾適合溫度的衣物
        var suitableItems = itemsList
            .Where(item => item.IsSuitableFor(weather.Temperature))
            .ToList();

        if (!suitableItems.Any())
            throw new DomainException("目前沒有適合的衣物", "NO_SUITABLE_ITEMS");

        // 步驟 2：選擇上衣
        var top = SelectTop(suitableItems);

        // 步驟 3：選擇下著
        var bottom = SelectBottom(suitableItems);

        // 步驟 4：創建穿搭組合
        return Outfit.Create(top, bottom, weather, occasion);
    }

    /// <summary>
    /// 選擇上衣
    /// MVP: 簡單選擇第一件適合的上衣
    /// TODO: 未來可根據場合、顏色搭配等規則優化
    /// </summary>
    private ClothingItem SelectTop(IEnumerable<ClothingItem> items)
    {
        var top = items
            .Where(i => i.Category.IsTop())
            .FirstOrDefault();

        if (top == null)
            throw new DomainException("沒有可用的上衣", "NO_AVAILABLE_TOP");

        return top;
    }

    /// <summary>
    /// 選擇下著
    /// MVP: 簡單選擇第一件適合的下著
    /// TODO: 未來可根據與上衣的配色協調性選擇
    /// </summary>
    private ClothingItem SelectBottom(IEnumerable<ClothingItem> items)
    {
        var bottom = items
            .Where(i => i.Category.IsBottom())
            .FirstOrDefault();

        if (bottom == null)
            throw new DomainException("沒有可用的下著", "NO_AVAILABLE_BOTTOM");

        return bottom;
    }
}
