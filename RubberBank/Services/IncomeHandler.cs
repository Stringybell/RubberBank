namespace RubberBank.Services;
using Types;

public class IncomeHandler(ILogger<TelegramMessageHandler> logger, RubberBankDatabaseHandler databaseHandler)
{
    public async Task<(bool Success, string Message)> AddIncomeAsync(
        long incomeId,
        DateTime date,
        decimal amount,
        ExpenseType type,
        string description,
        long? userId,
        RubberBankDatabaseType dbType = RubberBankDatabaseType.Incomes,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            logger.LogWarning("Rejected income {IncomeID}: invalid amount {Amount}", incomeId, amount);
            return (false, $"Invalid amount ({amount}) must be greater than 0");
        }

        if (string.IsNullOrEmpty(description))
        {
            logger.LogWarning("Rejected income {IncomeID}: invalid description {Description}", incomeId, description);
            return (false, $"Invalid description ({description}) must not be empty");
        }

        var newExpense = await databaseHandler.AddIncomes(incomeId,
            date,
            amount,
            type,
            description.Trim(),
            userId,
            cancellationToken);
        if (!newExpense) return (false, "Could not save the expense.");
        
        return (true, $"Income saved successfully");
        
    }
}