using System.Globalization;
using Dapper;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Data.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");
    private readonly IDbConnectionFactory _connectionFactory;

    public CategoryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(bool includeInactive = false)
    {
        const string sql = """
            SELECT
                c.Id,
                c.Name,
                c.IsActive,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 0 THEN 1 ELSE 0 END), 0) AS PassiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN p.StockQuantity ELSE 0 END), 0) AS TotalStockQuantity
            FROM Categories c
            LEFT JOIN Products p ON p.CategoryId = c.Id
            WHERE (@IncludeInactive = 1 OR c.IsActive = 1)
            GROUP BY c.Id, c.Name, c.IsActive
            ORDER BY c.Name ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<Category>(sql, new
        {
            IncludeInactive = includeInactive ? 1 : 0
        });

        return rows.ToList();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                c.Id,
                c.Name,
                c.IsActive,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 0 THEN 1 ELSE 0 END), 0) AS PassiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN p.StockQuantity ELSE 0 END), 0) AS TotalStockQuantity
            FROM Categories c
            LEFT JOIN Products p ON p.CategoryId = c.Id
            WHERE c.Id = @Id
            GROUP BY c.Id, c.Name, c.IsActive;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
    }

    public async Task<Category?> GetByNameAsync(string name, bool includeInactive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        const string sql = """
            SELECT
                c.Id,
                c.Name,
                c.IsActive,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 0 THEN 1 ELSE 0 END), 0) AS PassiveProductCount,
                COALESCE(SUM(CASE WHEN p.Id IS NOT NULL AND p.IsActive = 1 THEN p.StockQuantity ELSE 0 END), 0) AS TotalStockQuantity
            FROM Categories c
            LEFT JOIN Products p ON p.CategoryId = c.Id
            WHERE (@IncludeInactive = 1 OR c.IsActive = 1)
            GROUP BY c.Id, c.Name, c.IsActive
            ORDER BY c.IsActive DESC, c.Id ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var categories = await conn.QueryAsync<Category>(sql, new
        {
            IncludeInactive = includeInactive ? 1 : 0
        });

        return categories.FirstOrDefault(c => NamesMatch(c.Name, name));
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        const string sql = """
            SELECT Name
            FROM Categories
            WHERE (@ExcludeId IS NULL OR Id <> @ExcludeId);
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var existingNames = await conn.QueryAsync<string>(sql, new { ExcludeId = excludeId });

        return existingNames.Any(existing => NamesMatch(existing, name));
    }

    public async Task<int> AddAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        var name = NormalizeName(category.Name);

        const string sql = """
            INSERT INTO Categories (Name, IsActive)
            VALUES (@Name, @IsActive);
            SELECT last_insert_rowid();
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            Name = name,
            IsActive = category.IsActive ? 1 : 0
        });
    }

    public async Task UpdateAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        if (category.Id <= 0)
        {
            throw new BusinessException("Geçersiz kategori kimliği.");
        }

        var name = NormalizeName(category.Name);

        const string sql = """
            UPDATE Categories
            SET Name = @Name,
                IsActive = @IsActive
            WHERE Id = @Id;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(sql, new
        {
            category.Id,
            Name = name,
            IsActive = category.IsActive ? 1 : 0
        });
    }

    public async Task DeactivateAsync(int id)
    {
        if (id <= 0)
        {
            throw new BusinessException("Geçersiz kategori kimliği.");
        }

        const string sql = """
            UPDATE Categories
            SET IsActive = 0
            WHERE Id = @Id;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task ActivateAsync(int id)
        => await ActivateCategoryAsync(id, activateProducts: false);

    public async Task<(int ActiveProducts, int PassiveProducts, int SoldProducts)> GetCategoryUsageAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            return (0, 0, 0);
        }

        const string sql = """
            SELECT
                COALESCE(SUM(CASE WHEN p.IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveProducts,
                COALESCE(SUM(CASE WHEN p.IsActive = 0 THEN 1 ELSE 0 END), 0) AS PassiveProducts,
                COALESCE(SUM(CASE WHEN EXISTS (SELECT 1 FROM SaleItems si WHERE si.ProductId = p.Id) THEN 1 ELSE 0 END), 0) AS SoldProducts
            FROM Products p
            WHERE p.CategoryId = @CategoryId;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var row = await conn.QuerySingleAsync<CategoryUsageRow>(sql, new { CategoryId = categoryId });
        return (row.ActiveProducts, row.PassiveProducts, row.SoldProducts);
    }

    public async Task DeactivateWithProductsAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new BusinessException("Geçersiz kategori kimliği.");
        }

        const string deactivateCategorySql = """
            UPDATE Categories
            SET IsActive = 0
            WHERE Id = @CategoryId;
            """;

        const string deactivateProductsSql = """
            UPDATE Products
            SET IsActive = 0
            WHERE CategoryId = @CategoryId
              AND IsActive = 1;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(deactivateCategorySql, new { CategoryId = categoryId }, tx);
        await conn.ExecuteAsync(deactivateProductsSql, new { CategoryId = categoryId }, tx);

        tx.Commit();
    }

    public async Task ActivateCategoryAsync(int categoryId, bool activateProducts)
    {
        if (categoryId <= 0)
        {
            throw new BusinessException("Geçersiz kategori kimliği.");
        }

        const string activateCategorySql = """
            UPDATE Categories
            SET IsActive = 1
            WHERE Id = @CategoryId;
            """;

        const string activateProductsSql = """
            UPDATE Products
            SET IsActive = 1
            WHERE CategoryId = @CategoryId
              AND IsActive = 0;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(activateCategorySql, new { CategoryId = categoryId }, tx);
        if (activateProducts)
        {
            await conn.ExecuteAsync(activateProductsSql, new { CategoryId = categoryId }, tx);
        }

        tx.Commit();
    }

    public async Task DeletePermanentAsync(int categoryId, bool deleteUnsoldPassiveProducts)
    {
        if (categoryId <= 0)
        {
            throw new BusinessException("Geçersiz kategori kimliği.");
        }

        const string getCategoryStateSql = """
            SELECT IsActive
            FROM Categories
            WHERE Id = @CategoryId;
            """;

        const string getUsageSql = """
            SELECT
                COALESCE(SUM(CASE WHEN p.IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveProducts,
                COALESCE(SUM(CASE WHEN p.IsActive = 0 THEN 1 ELSE 0 END), 0) AS PassiveProducts,
                COALESCE(SUM(CASE WHEN EXISTS (SELECT 1 FROM SaleItems si WHERE si.ProductId = p.Id) THEN 1 ELSE 0 END), 0) AS SoldProducts
            FROM Products p
            WHERE p.CategoryId = @CategoryId;
            """;

        const string deleteMovementsSql = """
            DELETE FROM StockMovements
            WHERE ProductId IN (SELECT Id FROM Products WHERE CategoryId = @CategoryId);
            """;

        const string deleteProductsSql = """
            DELETE FROM Products
            WHERE CategoryId = @CategoryId;
            """;

        const string deleteCategorySql = """
            DELETE FROM Categories
            WHERE Id = @CategoryId;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var isActive = await conn.QuerySingleOrDefaultAsync<bool?>(getCategoryStateSql, new { CategoryId = categoryId }, tx);
        if (!isActive.HasValue)
        {
            throw new BusinessException("Silinecek kategori bulunamadı.");
        }

        if (isActive.Value)
        {
            throw new BusinessException("Aktif kategori doğrudan kalıcı olarak silinemez. Önce pasife alınız.");
        }

        var usage = await conn.QuerySingleAsync<CategoryUsageRow>(getUsageSql, new { CategoryId = categoryId }, tx);
        if (usage.SoldProducts > 0)
        {
            throw new BusinessException("Bu kategoriye bağlı ürünlerin geçmiş satış fişleri bulunduğu için kalıcı olarak silinemez.");
        }

        if (usage.ActiveProducts > 0)
        {
            throw new BusinessException("Bu kategoriye bağlı aktif ürünler bulunduğu için kalıcı olarak silinemez. Önce kategoriyi pasife alınız.");
        }

        if (usage.PassiveProducts > 0)
        {
            if (!deleteUnsoldPassiveProducts)
            {
                throw new BusinessException("Bu kategoriye bağlı pasif ürünler bulunduğu için kalıcı olarak silinemez.");
            }

            await conn.ExecuteAsync(deleteMovementsSql, new { CategoryId = categoryId }, tx);
            await conn.ExecuteAsync(deleteProductsSql, new { CategoryId = categoryId }, tx);
        }

        await conn.ExecuteAsync(deleteCategorySql, new { CategoryId = categoryId }, tx);
        tx.Commit();
    }

    private sealed class CategoryUsageRow
    {
        public int ActiveProducts { get; set; }
        public int PassiveProducts { get; set; }
        public int SoldProducts { get; set; }
    }

    private static bool NamesMatch(string left, string right)
    {
        var a = left.Trim();
        var b = right.Trim();
        return TurkishCulture.CompareInfo.Compare(a, b, CompareOptions.IgnoreCase) == 0
            || string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessException("Kategori adı boş olamaz.");
        }

        return name.Trim();
    }
}
