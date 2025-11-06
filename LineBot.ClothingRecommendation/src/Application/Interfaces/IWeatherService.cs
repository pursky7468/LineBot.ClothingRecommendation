using Domain.ValueObjects;

namespace Application.Interfaces;

/// <summary>
/// 天氣服務介面
/// 架構師說明：
/// - 這是外部服務的抽象（如 OpenWeatherMap API）
/// - Application 定義「需要什麼天氣資訊」
/// - Infrastructure 實作「如何呼叫外部 API」
/// - 未來可能擴展支援多個天氣服務提供者
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// 根據位置取得當前天氣
    /// </summary>
    /// <param name="location">位置資訊（城市名稱或座標）</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>天氣資訊</returns>
    /// <remarks>
    /// 架構師備註：
    /// - Location 參數暫時使用 string，未來可能改為 Location Value Object
    /// - 回傳 Weather Value Object（Domain 層定義）
    /// - Infrastructure 層負責將外部 API 的回應轉換為 Domain 物件
    /// </remarks>
    Task<Weather> GetCurrentWeatherAsync(string location, CancellationToken cancellationToken = default);
}
