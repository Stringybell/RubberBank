using Telegram.Bot.Types;

namespace RubberBank.Services;
using Inout;
public class ExpenseHandler(ILogger<TelegramMessageHandler> logger, RubberBankDatabaseHandler databaseHandler)
{
    public async Task<(bool Success, string Message)> AddExpenseAsync(
        long expenseId,
        DateTime date,
        int amount,
        ExpenseType type,
        string description,
        RubberBankDatabaseType dbType = RubberBankDatabaseType.Expenses,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            logger.LogWarning("Rejected expense {ExpenseId}: invalid amount {Amount}", expenseId, amount);
            return (false, $"Invalid amount ({amount}) must be greater than 0");
        }

        if (string.IsNullOrEmpty(description))
        {
            logger.LogWarning("Rejected expense {ExpenseId}: invalid description {Description}", expenseId, description);
            return (false, $"Invalid description ({description}) must not be empty");
        }

        var newExpense = await databaseHandler.AddExpenses(expenseId,
            date,
            amount,
            type,
            description.Trim(),
            dbType,
            cancellationToken);
        if (!newExpense) return (false, "Could not save the expense.");
        
        return (true, $"Expenses saved successfully");
        
    }
}