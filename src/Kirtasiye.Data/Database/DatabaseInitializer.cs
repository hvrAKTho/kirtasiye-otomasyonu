using System.Security.Cryptography;
using System.Text;
using Dapper;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Data.Database;

public static class DatabaseInitializer
{
    private static readonly string[] DefaultCategories =
    [
        "Kalem",
        "Defter",
        "Kağıt",
        "Dosyalama",
        "Boya"
    ];

    public static void Initialize(IDbConnectionFactory connectionFactory)
        => EnsureCreated(connectionFactory);

    public static void EnsureCreated(IDbConnectionFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        var schemaPath = ResolveSchemaPath();
        var sql = File.ReadAllText(schemaPath);

        using var connection = factory.CreateOpenConnection();
        connection.Execute(sql);

        using var tx = connection.BeginTransaction();

        var categoryCount = connection.ExecuteScalar<int>(
            "SELECT COUNT(1) FROM Categories;",
            transaction: tx);

        if (categoryCount == 0)
        {
            const string insertCategorySql = """
                INSERT OR IGNORE INTO Categories (Name, IsActive)
                VALUES (@Name, 1);
                """;

            foreach (var categoryName in DefaultCategories)
            {
                connection.Execute(insertCategorySql, new { Name = categoryName }, tx);
            }
        }

        var userCount = connection.ExecuteScalar<int>(
            "SELECT COUNT(1) FROM Users;",
            transaction: tx);

        if (userCount == 0)
        {
            const string insertAdminSql = """
                INSERT OR IGNORE INTO Users (Username, PasswordHash, FullName, Role, IsActive)
                VALUES (@Username, @PasswordHash, @FullName, @Role, 1);
                """;

            connection.Execute(insertAdminSql, new
            {
                Username = "admin",
                PasswordHash = ComputeSha256Hex("admin123"),
                FullName = "Sistem Yöneticisi",
                Role = "Admin"
            }, tx);
        }

        tx.Commit();
    }

    private static string ResolveSchemaPath()
    {
        var primaryPath = Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql");
        if (File.Exists(primaryPath))
        {
            return primaryPath;
        }

        var fallbackPath = Path.Combine(AppContext.BaseDirectory, "schema.sql");
        if (File.Exists(fallbackPath))
        {
            return fallbackPath;
        }

        throw new FileNotFoundException(
            $"Veritabanı şema dosyası bulunamadı: {primaryPath} veya {fallbackPath}",
            primaryPath);
    }

    private static string ComputeSha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
