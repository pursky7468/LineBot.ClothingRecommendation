using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Application.DTOs;

/// <summary>
/// 推薦結果 DTO
/// 架構師說明：
/// - DTO 只包含呈現層需要的資料
/// - 與 Domain Entity 不同，可包含計算欄位
/// - 使用靜態工廠方法從 Domain 轉換
/// - 這是 Application Layer 與 Presentation Layer 的契約
/// </summary>
public class RecommendationDto
{
    /// <summary>
    /// 上衣名稱
    /// </summary>
    public string TopItemName { get; set; } = string.Empty;

    /// <summary>
    /// 上衣顏色（十六進位格式）
    /// </summary>
    public string TopItemColor { get; set; } = string.Empty;

    /// <summary>
    /// 上衣類別
    /// </summary>
    public string TopItemCategory { get; set; } = string.Empty;

    /// <summary>
    /// 下著名稱
    /// </summary>
    public string BottomItemName { get; set; } = string.Empty;

    /// <summary>
    /// 下著顏色（十六進位格式）
    /// </summary>
    public string BottomItemColor { get; set; } = string.Empty;

    /// <summary>
    /// 下著類別
    /// </summary>
    public string BottomItemCategory { get; set; } = string.Empty;

    /// <summary>
    /// 推薦理由文字
    /// </summary>
    public string ReasonText { get; set; } = string.Empty;

    /// <summary>
    /// 當前溫度（攝氏）
    /// </summary>
    public int CurrentTemperature { get; set; }

    /// <summary>
    /// 場合
    /// </summary>
    public string Occasion { get; set; } = string.Empty;

    /// <summary>
    /// 從 Domain 物件轉換為 DTO
    /// </summary>
    /// <param name="outfit">穿搭組合實體</param>
    /// <param name="weather">天氣資訊</param>
    /// <returns>推薦結果 DTO</returns>
    /// <remarks>
    /// 架構師備註：
    /// - 此方法封裝了 Domain → DTO 的轉換邏輯
    /// - 避免在 Handler 中散落轉換程式碼
    /// - 未來如需調整 DTO 結構，只需修改此方法
    /// </remarks>
    public static RecommendationDto FromDomain(Outfit outfit, Weather weather)
    {
        return new RecommendationDto
        {
            TopItemName = outfit.Top.Name,
            TopItemColor = outfit.Top.PrimaryColor.HexCode,
            TopItemCategory = outfit.Top.Category.ToString(),
            BottomItemName = outfit.Bottom.Name,
            BottomItemColor = outfit.Bottom.PrimaryColor.HexCode,
            BottomItemCategory = outfit.Bottom.Category.ToString(),
            ReasonText = GenerateReasonText(outfit, weather),
            CurrentTemperature = weather.Temperature.Celsius,
            Occasion = GetOccasionDisplayName(outfit.Occasion)
        };
    }

    /// <summary>
    /// 產生推薦理由文字
    /// </summary>
    private static string GenerateReasonText(Outfit outfit, Weather weather)
    {
        return $"今天 {weather.Temperature.Celsius}°C，" +
               $"建議穿 {outfit.Top.Name} 搭配 {outfit.Bottom.Name}，" +
               $"適合{GetOccasionDisplayName(outfit.Occasion)}場合。";
    }

    /// <summary>
    /// 取得場合的顯示名稱
    /// </summary>
    private static string GetOccasionDisplayName(Domain.Enums.Occasion occasion)
    {
        return occasion switch
        {
            Domain.Enums.Occasion.Casual => "休閒",
            Domain.Enums.Occasion.Formal => "正式",
            _ => "未知"
        };
    }
}
