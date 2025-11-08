using Application.UseCases.GetRecommendation;
using Domain.Enums;
using isRock.LineBot;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// LINE Bot Webhook Controller
/// 架構師說明：
/// - 接收 LINE Platform 的 Webhook 請求
/// - 解析 LINE 訊息事件
/// - 使用 MediatR 發送 Command/Query 到 Application Layer
/// - 透過 LINE Bot SDK 回覆訊息給使用者
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly Bot _lineBot;
    private readonly IMediator _mediator;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(
        Bot lineBot,
        IMediator mediator,
        ILogger<WebhookController> logger)
    {
        _lineBot = lineBot ?? throw new ArgumentNullException(nameof(lineBot));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// LINE Webhook 端點
    /// </summary>
    /// <remarks>
    /// 架構師備註：
    /// - LINE Platform 會 POST 事件到這個端點
    /// - 目前實作 MVP 功能：接收文字訊息並回覆穿搭推薦
    /// - 未來可擴展：Rich Menu, Flex Message, 圖片上傳等
    /// </remarks>
    [HttpPost]
    public async Task<IActionResult> Post()
    {
        try
        {
            // 1. 讀取 Webhook 請求內容
            using var reader = new StreamReader(Request.Body);
            var requestBody = await reader.ReadToEndAsync();

            // 2. 解析 LINE Webhook 事件
            var receivedMessages = isRock.LineBot.Utility.Parsing(requestBody);

            // 3. 處理每個事件
            foreach (var ev in receivedMessages.events)
            {
                // 目前只處理文字訊息
                if (ev.type != "message" || ev.message.type != "text")
                    continue;

                var userId = ev.source.userId;
                var messageText = ev.message.text;

                _logger.LogInformation("Received message from {UserId}: {Message}", userId, messageText);

                // 4. 根據訊息內容決定回覆
                string replyMessage;

                // MVP: 簡單關鍵字匹配
                if (messageText.Contains("推薦") || messageText.Contains("穿搭") || messageText.Contains("今天穿什麼"))
                {
                    // 呼叫 Application Layer 取得推薦
                    var command = new GetRecommendationCommand(userId, Occasion.Casual);
                    var recommendation = await _mediator.Send(command);

                    replyMessage = $"今天建議穿搭：\n" +
                                   $"👕 上衣：{recommendation.TopItemName}\n" +
                                   $"👖 下著：{recommendation.BottomItemName}\n" +
                                   $"🌡️ 目前溫度：{recommendation.CurrentTemperature}°C\n" +
                                   $"📍 場合：{recommendation.Occasion}";
                }
                else
                {
                    // 預設回覆
                    replyMessage = "您好！我是穿搭推薦助手 👔\n\n" +
                                   "請說「推薦」或「今天穿什麼」來取得穿搭建議！";
                }

                // 5. 回覆訊息給使用者
                _lineBot.ReplyMessage(ev.replyToken, replyMessage);

                _logger.LogInformation("Replied to {UserId}: {Reply}", userId, replyMessage);
            }

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing LINE webhook");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Health Check 端點
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}
