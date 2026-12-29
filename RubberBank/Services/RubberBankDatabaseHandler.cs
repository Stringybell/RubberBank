namespace RubberBank.Services;

using Microsoft.Data.Sqlite;

public class RubberBankDatabaseHandler
{
    private const string DefaultDbName = "RubberBank.db";
    private readonly string _connectionString;

    public RubberBankDatabaseHandler(string dbPath = DefaultDbName)
    {
        _connectionString = $"Data Source={dbPath}";
    }
}