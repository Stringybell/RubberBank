namespace RubberBank.Services;
using Types;

using Microsoft.Data.Sqlite;

public enum RubberBankDatabaseType
{
    Default,
    Users,
    RubberBank,
}
public class RubberBankDatabaseHandler
{
    
 
    private readonly string _motherDirectory;
    public RubberBankDatabaseHandler(string dbPath = "Data")
    {

        _motherDirectory = dbPath;
        Directory.CreateDirectory(_motherDirectory);
    }

    //Creates an SQLiteConnection using dbType
    private SqliteConnection CreateConnection(RubberBankDatabaseType dbType)
    {
        var dbPath = Path.Combine(_motherDirectory, $"{dbType}.db");
        return new SqliteConnection($"Data Source={dbPath};");
    }
    //Creates an SQLiteConnection using UserID
    private SqliteConnection TelegramConnection(long? telegramUserId)
    {
        var telegramIdPath = Path.Combine(_motherDirectory, $"{telegramUserId}.db");
        return new SqliteConnection($"Data Source={telegramIdPath};");
    }
    //Calls CreateConnection and DbTypes list to connect to User.db and verify the authorization lvl
    public async Task<bool> UserAuthorization(
        long telegramUserId,
        int mLvl,
        CancellationToken cancellationToken = default,
        RubberBankDatabaseType dbType = RubberBankDatabaseType.Default
        )
    {
        await using var connection = CreateConnection(dbType);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
                              SELECT 1
                              FROM AuthorizedUsers
                              WHERE TelegramUserId = @id
                              AND AuthorizationLevel >= @minLevel
                              LIMIT 1;
                              """;
        command.Parameters.AddWithValue("@id", telegramUserId);
        command.Parameters.AddWithValue("@minLevel", mLvl);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is not null;
    }
    //Calls TelegramConnection to add an expense in the {SenderID}.db
    public async Task<bool> AddExpenses(
        
        long ExpenseID,
        DateTime Date,
        decimal Amount,
        ExpenseType Type, 
        string Description,
        long? UserId,
        CancellationToken cancellationToken = default
        
        )
    {
        await using var connection = TelegramConnection(UserId);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = 
                              """
                              CREATE TABLE IF NOT EXISTS Expenses (
                                  ExpenseId INTEGER PRIMARY KEY,
                                  Date INTEGER NOT NULL,
                                  Amount INTEGER NOT NULL,
                                  Type TEXT NOT NULL,
                                  Description TEXT NOT NULL
                              );
                              
                              INSERT INTO Expenses (ExpenseId, Date, Amount, Type, Description)
                              VALUES (@id, @date, @amount, @type, @description);
                              """
                              ;
        command.Parameters.AddWithValue("@id", ExpenseID);
        command.Parameters.AddWithValue("@date", Date);
        command.Parameters.AddWithValue("@amount", Amount);
        command.Parameters.AddWithValue("@type", Type.ToString());
        command.Parameters.AddWithValue("@description", Description);
        var result = await command.ExecuteNonQueryAsync(cancellationToken);
        return result > 0;
    }
    //Calls TelegramConnection to add an income in the {SenderID}.db
    public async Task<bool> AddIncomes(
        
        long IncomeID,
        DateTime Date,
        decimal Amount,
        ExpenseType Type, 
        string Description,
        long? UserId,
        CancellationToken cancellationToken = default
        
    )
    {
        await using var connection = TelegramConnection(UserId);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = 
            """
            CREATE TABLE IF NOT EXISTS Incomes (
                IncomeID INTEGER PRIMARY KEY,
                Date INTEGER NOT NULL,
                Amount INTEGER NOT NULL,
                Type TEXT NOT NULL,
                Description TEXT NOT NULL
            );

            INSERT INTO Incomes (IncomeID, Date, Amount, Type, Description)
            VALUES (@id, @date, @amount, @type, @description);
            """
            ;
        command.Parameters.AddWithValue("@id", IncomeID);
        command.Parameters.AddWithValue("@date", Date);
        command.Parameters.AddWithValue("@amount", Amount);
        command.Parameters.AddWithValue("@type", Type.ToString());
        command.Parameters.AddWithValue("@description", Description);
        var result = await command.ExecuteNonQueryAsync(cancellationToken);
        return result > 0;
    }
    
}