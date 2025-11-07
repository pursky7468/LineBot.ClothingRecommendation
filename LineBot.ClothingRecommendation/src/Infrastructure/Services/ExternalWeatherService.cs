using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.ValueObjects;

namespace Infrastructure.Services;

/// <summary>
/// 外部天氣服務實作（Mock 版本）
/// 架構師說明：
/// - 實作 Application Layer 定義的 IWeatherService 介面
/// - 目前使用 Mock 資料，未來可替換為真實 API（如 OpenWeatherMap）
/// - 回傳 Domain 的 Weather Value Object
/// - TODO: 整合真實天氣 API（Sprint 4）
/// </summary>
public class ExternalWeatherService : IWeatherService
{
    /// <summary>
    /// 取得當前天氣資訊
    /// </summary>
    /// <param name="location">位置（城市名稱）</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>天氣資訊</returns>
    /// <remarks>
    /// 架構師備註：
    /// - 目前固定回傳 25°C（Mock 資料）
    /// - 未來實作：
    ///   1. 呼叫 OpenWeatherMap API
    ///   2. 將 JSON 回應轉換為 Weather VO
    ///   3. 處理 API 錯誤（timeout, rate limit 等）
    ///   4. 加入快取機制（相同位置 5 分鐘內不重複呼叫）
    /// - location 參數目前未使用，未來用於 API 呼叫
    /// </remarks>
    public Task<Weather> GetCurrentWeatherAsync(string location, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be empty", nameof(location));

        // TODO: 整合真實 API
        // 目前回傳固定溫度
        var temperature = Temperature.FromCelsius(25);
        var weather = Weather.Create(temperature);

        return Task.FromResult(weather);
    }
}
