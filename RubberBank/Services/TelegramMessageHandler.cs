namespace RubberBank.Services;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

public class TelegramMessageHandler(ILogger<TelegramMessageHandler> logger)
{
    public async Task HandleAsync(
        ITelegramBotClient bot,
        Message msg,
        UpdateType type,
        CancellationToken cancellationToken)
    {
        if (msg.Text is null) return;

        logger.LogInformation("Received {type} '{text}' in {chat}", type, msg.Text, msg.Chat);
        // Commands Logic
        var reply = msg.Text switch
        {
            "/start" => "Welcome to RubberBank!",
            "/ping" => "pong",
            "/spesa" => "Spesa",
            _ => $"{msg.From} said: {msg.Text}"
        };

        await bot.SendMessage(msg.Chat, reply, cancellationToken: cancellationToken);
    }
}