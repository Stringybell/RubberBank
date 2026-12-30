namespace RubberBank.Services;

using Microsoft.Data.Sqlite;

public enum RubberBankDatabaseType
{
    Users,
    RubberBank
}
public class RubberBankDatabaseHandler
{
    
 
    private readonly string _MotherDirectory;
    public RubberBankDatabaseHandler(string dbPath = "Data")
    {

        _MotherDirectory = dbPath;
        Directory.CreateDirectory(_MotherDirectory);
    }


    public SqliteConnection createConnection(RubberBankDatabaseType dbType)
    {
        var dbPath = Path.Combine(_MotherDirectory, $"{dbType}.db");
        return new SqliteConnection($"Data Source={dbPath};");
    }


    public async Task<bool> UserAuthorization(
        long TelegramUserId,
        int mLvl = 4,
        CancellationToken cancellationToken = default,
        RubberBankDatabaseType dbType = RubberBankDatabaseType.RubberBank
        )
    {
        await using var connection = createConnection(dbType);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
                              SELECT 1
                              FROM AuthorizedUsers
                              WHERE TelegramUserId = @id
                                AND AuthorizationLevel > @minLevel
                              LIMIT 1;
                              """;
        command.Parameters.AddWithValue("@id", TelegramUserId);
        command.Parameters.AddWithValue("@minLevel", mLvl);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is not null;
    }
}