namespace RubberBank.Services;

using Microsoft.Data.Sqlite;

public enum RubberBankDatabaseType
{
    Users,
    RubberBank
}
public class RubberBankDatabaseHandler
{
    
 
    private readonly string _motherDirectory;
    public RubberBankDatabaseHandler(string dbPath = "Data")
    {

        _motherDirectory = dbPath;
        Directory.CreateDirectory(_motherDirectory);
    }


    private SqliteConnection CreateConnection(RubberBankDatabaseType dbType)
    {
        var dbPath = Path.Combine(_motherDirectory, $"{dbType}.db");
        return new SqliteConnection($"Data Source={dbPath};");
    }


    public async Task<bool> UserAuthorization(
        long telegramUserId,
        int mLvl = 4,
        CancellationToken cancellationToken = default,
        RubberBankDatabaseType dbType = RubberBankDatabaseType.RubberBank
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
}