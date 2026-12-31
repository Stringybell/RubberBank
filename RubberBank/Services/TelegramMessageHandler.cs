namespace RubberBank.Services;
using Types;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;


public class TelegramMessageHandler(ILogger<TelegramMessageHandler> logger, RubberBankDatabaseHandler databaseHandler, UserAuthorizationHandler auth, ExpenseHandler expenseHandler)
{
    public async Task HandleAsync(
        ITelegramBotClient bot,
        Message msg,
        UpdateType type,
        CancellationToken cancellationToken)
    {
        if (msg.Text is null) return;
        long? SenderID = msg.From?.Id;
        if (SenderID is null || ! await auth.IsAuthorized(SenderID, cancellationToken: cancellationToken)) 
        {
            logger.LogWarning("Unauthorized access attempt from ID: {SenderId} in {Chat}", SenderID, msg.Chat);
            return; 
        }
        await bot.SendMessage(msg.Chat, $"User {SenderID} Authorized", cancellationToken: cancellationToken);
        

        logger.LogInformation("Received {type} '{text}' in {chat}", type, msg.Text, msg.Chat);
        // Commands Logic
        var reply = msg.Text switch
        {
            "/start" => "Welcome to RubberBank!",
            "/ping" => "pong",
            "/spesa" => "Spesa",
            _ => $"{msg.From} said: {msg.Text}"
        };
        if (msg.Text.StartsWith("-"))
        {
            var messageamount = int.Parse(msg.Text.Substring(1));
            var (_, message) = await expenseHandler.AddExpenseAsync(
                dbType: RubberBankDatabaseType.Expenses,
                expenseId: msg.MessageId,
                date: DateTime.Now,
                amount: messageamount ,
                type: ExpenseType.Food,
                description: "Spesa",
                cancellationToken: cancellationToken);
            logger.LogInformation("Added expense");
            reply = message;
        }

        await bot.SendMessage(msg.Chat, reply, cancellationToken: cancellationToken);
    }
    
}