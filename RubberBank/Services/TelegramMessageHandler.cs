namespace RubberBank.Services;
using Types;

using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;


public class TelegramMessageHandler(ILogger<TelegramMessageHandler> logger, RubberBankDatabaseHandler databaseHandler, UserAuthorizationHandler auth, ExpenseHandler expenseHandler, IncomeHandler incomeHandler)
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
            
            
            var telegramMsg = msg.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // If TelegramMsg is longer than 2 segments get the second as type, otherwise use type : Other
            var typeGet = telegramMsg.Length >= 2 ? telegramMsg[1] : "Other";
            // Parses amount as decimal from Telegram Message after the "-"
            var amountMessage = decimal.Parse(telegramMsg[0].Substring(1));
            //Parses as Enum the typeGet otherwise, if it exists it's used otherwise it uses Other as default
            var parseType = Enum.TryParse<ExpenseType>(typeGet, ignoreCase: true, out var parsed) ? parsed : ExpenseType.Other;
            //Merges the single splits after the Type into a string
            var descriptionGet = telegramMsg.Length >= 3 ? string.Join(' ',telegramMsg[2..] ): "No description";
            
            var (_, message) = await expenseHandler.AddExpenseAsync(
                dbType: RubberBankDatabaseType.Expenses,
                expenseId: msg.MessageId,
                date: DateTime.Now,
                amount: amountMessage ,
                type: parseType,
                description: descriptionGet,
                cancellationToken: cancellationToken);
            logger.LogInformation("Added expense");
            reply = message;
        }
        if (msg.Text.StartsWith("+"))
        {
            
            
            var telegramMsg = msg.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // If TelegramMsg is longer than 2 segments get the second as type, otherwise use type : Other
            var typeGet = telegramMsg.Length >= 2 ? telegramMsg[1] : "Other";
            // Parses amount as decimal from Telegram Message after the "-"
            var amountMessage = decimal.Parse(telegramMsg[0].Substring(1));
            //Parses as Enum the typeGet otherwise, if it exists it's used otherwise it uses Other as default
            var parseType = Enum.TryParse<ExpenseType>(typeGet, ignoreCase: true, out var parsed) ? parsed : ExpenseType.Other;
            //Merges the single splits after the Type into a string
            var descriptionGet = telegramMsg.Length >= 3 ? string.Join(' ',telegramMsg[2..] ): "No description";
            
            var (_, message) = await incomeHandler.AddIncomeAsync(
                dbType: RubberBankDatabaseType.Incomes,
                incomeId: msg.MessageId,
                date: DateTime.Now,
                amount: amountMessage ,
                type: parseType,
                description: descriptionGet,
                cancellationToken: cancellationToken);
            logger.LogInformation("Added Income");
            reply = message;
        }

        await bot.SendMessage(msg.Chat, reply, cancellationToken: cancellationToken);
    }
    
}