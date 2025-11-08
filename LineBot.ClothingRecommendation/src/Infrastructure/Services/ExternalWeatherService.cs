using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

/// <summary>
/// 外部天氣服務實作（OpenWeatherMap API）
/// 架構師說明：
/// - 實作 Application Layer 定義的 IWeatherService 介面
/// - 整合 OpenWeatherMap API 取得即時天氣資料
/// - 回傳 Domain 的 Weather Value Object
/// - 支援降級機制：API 失敗時回傳預設溫度
/// </summary>
public class ExternalWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<ExternalWeatherService> _logger;
    private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";

    public ExternalWeatherService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<ExternalWeatherService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // 從 appsettings.json 讀取 API Key
        _apiKey = configuration["OpenWeatherMap:ApiKey"] ?? string.Empty;
    }

    /// <summary>
    /// 取得當前天氣資訊
    /// </summary>
    /// <param name="location">位置（城市名稱）</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>天氣資訊</returns>
    public async Task<Weather> GetCurrentWeatherAsync(string location, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be empty", nameof(location));

        // 如果沒有設定 API Key，使用 Mock 資料
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            _logger.LogWarning("OpenWeatherMap API Key not configured, using mock data (25°C)");
            var mockTemperature = Temperature.FromCelsius(25);
            return Weather.Create(mockTemperature);
        }

        try
        {
            // 呼叫 OpenWeatherMap API
            var url = $"{BaseUrl}?q={Uri.EscapeDataString(location)}&appid={_apiKey}&units=metric";

            _logger.LogInformation("Fetching weather for location: {Location}", location);

            var response = await _httpClient.GetFromJsonAsync<OpenWeatherMapResponse>(
                url,
                cancellationToken);

            if (response == null || response.Main == null)
            {
                _logger.LogWarning("Invalid response from OpenWeatherMap API");
                return GetFallbackWeather();
            }

            // 將 API 回應轉換為 Domain Value Object
            var temperatureCelsius = (int)Math.Round(response.Main.Temp);
            var temperature = Temperature.FromCelsius(temperatureCelsius);

            _logger.LogInformation("Weather fetched successfully: {Temperature}°C", temperatureCelsius);

            return Weather.Create(temperature);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching weather from OpenWeatherMap");
            return GetFallbackWeather();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching weather");
            return GetFallbackWeather();
        }
    }

    /// <summary>
    /// 降級機制：當 API 失敗時回傳預設溫度
    /// </summary>
    private Weather GetFallbackWeather()
    {
        _logger.LogWarning("Using fallback weather data (25°C)");
        var temperature = Temperature.FromCelsius(25);
        return Weather.Create(temperature);
    }

    /// <summary>
    /// OpenWeatherMap API 回應格式
    /// </summary>
    private class OpenWeatherMapResponse
    {
        public MainData? Main { get; set; }

        public class MainData
        {
            public double Temp { get; set; }
        }
    }
}
