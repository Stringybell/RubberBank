namespace RubberBank.Services;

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
    
    public Task<bool> AddExpense(long entryId,DateTime date, decimal amount, string category, string description, long? userId, CancellationToken cancellationToken = default)
        => AddEntry("Expenses",entryId,date, amount, category, description, userId, cancellationToken);
    public Task<bool> AddIncome(long entryId,DateTime date, decimal amount, string category, string description, long? userId, CancellationToken cancellationToken = default)
        => AddEntry("Income",entryId,date, amount, category, description, userId, cancellationToken);
    
    public async Task<bool> AddEntry(
        string entryType,
        long entryId,
        DateTime date,
        decimal amount, 
        string category, 
        string description, 
        long? userId, 
        CancellationToken cancellationToken
        )
    {
        await using var connection = TelegramConnection(userId);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
                               CREATE TABLE IF NOT EXISTS {entryType} (
                                   EntryId INTEGER PRIMARY KEY,
                                   Date TEXT NOT NULL,
                                   Amount NUMERIC NOT NULL,
                                   Type TEXT NOT NULL,
                                   Description TEXT NOT NULL
                               );

                               INSERT INTO {entryType} (EntryId, Date, Amount, Type, Description)
                               VALUES (@id, @date, @amount, @type, @description);
                               """;

        command.Parameters.AddWithValue("@id", entryId);
        command.Parameters.AddWithValue("@date", date);
        command.Parameters.AddWithValue("@amount", amount);
        command.Parameters.AddWithValue("@type", category);
        command.Parameters.AddWithValue("@description", description);


        var result = await command.ExecuteNonQueryAsync(cancellationToken);
        return result > 0;
    }
}