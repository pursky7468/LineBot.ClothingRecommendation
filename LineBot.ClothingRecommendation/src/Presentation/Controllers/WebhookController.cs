using Application.UseCases.AddClothingItem;
using Application.UseCases.GetRecommendation;
using Application.UseCases.RegisterUser;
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

                // 關鍵字匹配處理
                if (messageText.Contains("註冊") || messageText.Contains("開始") || messageText.ToLower().Contains("hello"))
                {
                    // 使用者註冊
                    var registerCommand = new RegisterUserCommand(userId, "LINE使用者", "Taipei");
                    var result = await _mediator.Send(registerCommand);

                    if (result.IsNewUser)
                    {
                        replyMessage = $"👋 歡迎使用穿搭推薦助手！\n\n" +
                                       $"您已成功註冊\n" +
                                       $"請使用以下指令：\n" +
                                       $"• 輸入「推薦」取得穿搭建議\n" +
                                       $"• 輸入「新增衣物」管理衣櫃";
                    }
                    else
                    {
                        replyMessage = "歡迎回來！您已經註冊過了 😊";
                    }
                }
                else if (messageText.Contains("推薦") || messageText.Contains("穿搭") || messageText.Contains("今天穿什麼"))
                {
                    // 取得穿搭推薦
                    var command = new GetRecommendationCommand(userId, Occasion.Casual);
                    var recommendation = await _mediator.Send(command);

                    replyMessage = $"今天建議穿搭：\n" +
                                   $"👕 上衣：{recommendation.TopItemName}\n" +
                                   $"👖 下著：{recommendation.BottomItemName}\n" +
                                   $"🌡️ 目前溫度：{recommendation.CurrentTemperature}°C\n" +
                                   $"📍 場合：{recommendation.Occasion}";
                }
                else if (messageText.Contains("新增衣物"))
                {
                    // 新增衣物（示範用）
                    var addClothingCommand = new AddClothingItemCommand(
                        userId,
                        "白色T恤",
                        ClothingCategory.Top,
                        20,
                        35,
                        "#FFFFFF");
                    var result = await _mediator.Send(addClothingCommand);

                    replyMessage = $"✅ 衣物已新增：{result.Name}\n" +
                                   $"類別：{result.Category}\n" +
                                   $"適合溫度：{result.MinTemperature}°C - {result.MaxTemperature}°C";
                }
                else
                {
                    // 預設回覆
                    replyMessage = "您好！我是穿搭推薦助手 👔\n\n" +
                                   "請使用以下指令：\n" +
                                   "• 輸入「註冊」開始使用\n" +
                                   "• 輸入「推薦」取得穿搭建議\n" +
                                   "• 輸入「新增衣物」管理衣櫃";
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
