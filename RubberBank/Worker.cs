namespace RubberBank;

using RubberBank.Services;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

public class Worker(
    ILogger<Worker> logger,
    IConfiguration configuration,
    TelegramMessageHandler messageHandler) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var token = configuration["RubberBankBotAPI"] ?? throw new InvalidOperationException("Token is required");

        var bot = new TelegramBotClient(token, cancellationToken: stoppingToken);
        var me = await bot.GetMe(stoppingToken);

        bot.OnMessage += async (Message msg, UpdateType type) =>
        {
            await messageHandler.HandleAsync(bot, msg, type, stoppingToken);
        };

        logger.LogInformation("@{username} is running...", me.Username);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}