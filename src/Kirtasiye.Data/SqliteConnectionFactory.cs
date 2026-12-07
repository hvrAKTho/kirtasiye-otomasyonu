using System.Data;
using Dapper;
using Kirtasiye.Core.Interfaces;
using Microsoft.Data.Sqlite;

namespace Kirtasiye.Data;

public sealed class SqliteConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    static SqliteConnectionFactory()
    {
        SqliteTypeHandlers.Register();
    }

    public SqliteConnectionFactory(string dbFilePath)
    {
        if (string.IsNullOrWhiteSpace(dbFilePath))
        {
            throw new ArgumentException("Veritabanı dosya yolu veya bağlantı dizesi boş olamaz.", nameof(dbFilePath));
        }

        _connectionString = dbFilePath.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)
            ? dbFilePath
            : $"Data Source={dbFilePath};Foreign Keys=True;";
    }

    public IDbConnection CreateOpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            connection.Open();
            connection.Execute("PRAGMA foreign_keys = ON;");
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
