using System.Data;
using System.Globalization;
using Dapper;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Data.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");
    private readonly IDbConnectionFactory _connectionFactory;

    public ProductRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<Product?> GetByIdAsync(int id, IDbTransaction? tx = null)
    {
        const string sql = """
            SELECT
                p.Id,
                p.Barcode,
                p.Name,
                p.CategoryId,
                COALESCE(c.Name, '') AS CategoryName,
                p.PurchasePrice,
                p.SalePrice,
                p.StockQuantity,
                p.MinStockLevel,
                p.IsActive,
                p.CreatedAt
            FROM Products p
            LEFT JOIN Categories c ON c.Id = p.CategoryId
            WHERE p.Id = @Id;
            """;

        if (tx is not null)
        {
            var txConn = tx.Connection ?? throw new InvalidOperationException("İşlem bağlantısı geçersiz.");
            return await txConn.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id }, tx);
        }

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<Product?> GetByBarcodeAsync(string barcode, bool includeInactive = false)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return null;
        }

        const string sql = """
            SELECT
                p.Id,
                p.Barcode,
                p.Name,
                p.CategoryId,
                COALESCE(c.Name, '') AS CategoryName,
                p.PurchasePrice,
                p.SalePrice,
                p.StockQuantity,
                p.MinStockLevel,
                p.IsActive,
                p.CreatedAt
            FROM Products p
            LEFT JOIN Categories c ON c.Id = p.CategoryId
            WHERE p.Barcode = @Barcode COLLATE NOCASE
              AND (@IncludeInactive = 1 OR p.IsActive = 1)
            ORDER BY p.IsActive DESC, p.Id ASC
            LIMIT 1;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.QueryFirstOrDefaultAsync<Product>(sql, new
        {
            Barcode = barcode.Trim(),
            IncludeInactive = includeInactive ? 1 : 0
        });
    }

    public async Task<bool> ExistsByBarcodeAsync(string barcode, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return false;
        }

        const string sql = """
            SELECT COUNT(1)
            FROM Products
            WHERE Barcode = @Barcode COLLATE NOCASE
              AND (@ExcludeId IS NULL OR Id <> @ExcludeId);
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var count = await conn.ExecuteScalarAsync<int>(sql, new
        {
            Barcode = barcode.Trim(),
            ExcludeId = excludeId
        });

        return count > 0;
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(
        string? keyword,
        int? categoryId = null,
        bool onlyLowStock = false,
        bool includeInactive = false)
    {
        string? keywordPattern = null;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var escaped = keyword.Trim()
                .Replace(@"\", @"\\", StringComparison.Ordinal)
                .Replace("%", @"\%", StringComparison.Ordinal)
                .Replace("_", @"\_", StringComparison.Ordinal);
            keywordPattern = $"%{escaped}%";
        }

        const string sql = """
            SELECT
                p.Id,
                p.Barcode,
                p.Name,
                p.CategoryId,
                COALESCE(c.Name, '') AS CategoryName,
                p.PurchasePrice,
                p.SalePrice,
                p.StockQuantity,
                p.MinStockLevel,
                p.IsActive,
                p.CreatedAt
            FROM Products p
            LEFT JOIN Categories c ON c.Id = p.CategoryId
            WHERE (@IncludeInactive = 1 OR p.IsActive = 1)
              AND (@KeywordPattern IS NULL OR p.Barcode LIKE @KeywordPattern ESCAPE '\' OR p.Name LIKE @KeywordPattern ESCAPE '\')
              AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
              AND (@OnlyLowStock = 0 OR p.StockQuantity <= p.MinStockLevel)
            ORDER BY p.IsActive DESC, p.Name ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<Product>(sql, new
        {
            KeywordPattern = keywordPattern,
            CategoryId = categoryId,
            OnlyLowStock = onlyLowStock ? 1 : 0,
            IncludeInactive = includeInactive ? 1 : 0
        });

        return rows.ToList();
    }

    public async Task<IReadOnlyList<Product>> FindByNameAsync(string name, bool includeInactive = true, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return [];
        }

        const string sql = """
            SELECT
                p.Id,
                p.Barcode,
                p.Name,
                p.CategoryId,
                COALESCE(c.Name, '') AS CategoryName,
                p.PurchasePrice,
                p.SalePrice,
                p.StockQuantity,
                p.MinStockLevel,
                p.IsActive,
                p.CreatedAt
            FROM Products p
            LEFT JOIN Categories c ON c.Id = p.CategoryId
            WHERE (@IncludeInactive = 1 OR p.IsActive = 1)
              AND (@ExcludeId IS NULL OR p.Id <> @ExcludeId)
            ORDER BY p.IsActive ASC, p.Id ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<Product>(sql, new
        {
            IncludeInactive = includeInactive ? 1 : 0,
            ExcludeId = excludeId
        });

        var target = name.Trim();
        return rows
            .Where(p => NamesMatch(p.Name, target))
            .ToList();
    }

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync()
    {
        const string sql = """
            SELECT
                p.Id,
                p.Barcode,
                p.Name,
                p.CategoryId,
                COALESCE(c.Name, '') AS CategoryName,
                p.PurchasePrice,
                p.SalePrice,
                p.StockQuantity,
                p.MinStockLevel,
                p.IsActive,
                p.CreatedAt
            FROM Products p
            LEFT JOIN Categories c ON c.Id = p.CategoryId
            WHERE p.IsActive = 1
              AND p.StockQuantity <= p.MinStockLevel
            ORDER BY p.StockQuantity ASC, p.Name ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<Product>(sql);
        return rows.ToList();
    }

    public async Task<int> AddAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        ValidateProduct(product);

        var now = DateTime.Now;
        var createdAt = product.CreatedAt == default ? now : product.CreatedAt;

        const string insertProductSql = """
            INSERT INTO Products (Barcode, Name, CategoryId, PurchasePrice, SalePrice, StockQuantity, MinStockLevel, IsActive, CreatedAt)
            VALUES (@Barcode, @Name, @CategoryId, @PurchasePrice, @SalePrice, @StockQuantity, @MinStockLevel, 1, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        const string insertMovementSql = """
            INSERT INTO StockMovements (ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt)
            VALUES (@ProductId, @MovementType, @QuantityChange, NULL, @Note, @CreatedAt);
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var productId = await conn.ExecuteScalarAsync<int>(insertProductSql, new
        {
            Barcode = product.Barcode.Trim(),
            Name = product.Name.Trim(),
            product.CategoryId,
            product.PurchasePrice,
            product.SalePrice,
            product.StockQuantity,
            product.MinStockLevel,
            CreatedAt = createdAt
        }, tx);

        if (product.StockQuantity > 0)
        {
            await conn.ExecuteAsync(insertMovementSql, new
            {
                ProductId = productId,
                MovementType = StockMovementType.In.ToString(),
                QuantityChange = product.StockQuantity,
                Note = "İlk Açılış Stoğu",
                CreatedAt = now
            }, tx);
        }

        tx.Commit();
        return productId;
    }

    public async Task UpdateAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.Id <= 0)
        {
            throw new BusinessException("Geçersiz ürün kimliği.");
        }

        ValidateProduct(product);

        const string sql = """
            UPDATE Products
            SET Barcode = @Barcode,
                Name = @Name,
                CategoryId = @CategoryId,
                PurchasePrice = @PurchasePrice,
                SalePrice = @SalePrice,
                MinStockLevel = @MinStockLevel
            WHERE Id = @Id;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(sql, new
        {
            product.Id,
            Barcode = product.Barcode.Trim(),
            Name = product.Name.Trim(),
            product.CategoryId,
            product.PurchasePrice,
            product.SalePrice,
            product.MinStockLevel
        });
    }

    public async Task DeactivateAsync(int id)
    {
        if (id <= 0)
        {
            throw new BusinessException("Geçersiz ürün kimliği.");
        }

        const string sql = """
            UPDATE Products
            SET IsActive = 0
            WHERE Id = @Id;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task ActivateAsync(int id)
        => await ActivateProductAsync(id, activateParentCategory: false);

    public async Task<int> GetSalesCountAsync(int productId)
    {
        if (productId <= 0)
        {
            return 0;
        }

        const string sql = """
            SELECT COUNT(1)
            FROM SaleItems
            WHERE ProductId = @ProductId;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { ProductId = productId });
    }

    public async Task ActivateProductAsync(int productId, bool activateParentCategory = false)
    {
        if (productId <= 0)
        {
            throw new BusinessException("Geçersiz ürün kimliği.");
        }

        const string getParentSql = """
            SELECT
                p.Id AS ProductId,
                p.CategoryId,
                c.Name AS CategoryName,
                c.IsActive AS CategoryIsActive
            FROM Products p
            INNER JOIN Categories c ON c.Id = p.CategoryId
            WHERE p.Id = @ProductId;
            """;

        const string activateCategorySql = """
            UPDATE Categories
            SET IsActive = 1
            WHERE Id = @CategoryId;
            """;

        const string activateProductSql = """
            UPDATE Products
            SET IsActive = 1
            WHERE Id = @ProductId;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var info = await conn.QuerySingleOrDefaultAsync<ProductCategoryStateRow>(getParentSql, new { ProductId = productId }, tx);
        if (info is null)
        {
            throw new BusinessException("Ürün bulunamadı.");
        }

        if (!info.CategoryIsActive)
        {
            if (!activateParentCategory)
            {
                throw new BusinessException(
                    $"Ürünün bağlı olduğu '{info.CategoryName}' kategorisi pasif durumda olduğu için ürün aktifleştirilemez.");
            }

            await conn.ExecuteAsync(activateCategorySql, new { info.CategoryId }, tx);
        }

        await conn.ExecuteAsync(activateProductSql, new { ProductId = productId }, tx);
        tx.Commit();
    }

    public async Task DeletePermanentAsync(int productId)
    {
        if (productId <= 0)
        {
            throw new BusinessException("Geçersiz ürün kimliği.");
        }

        const string getProductStateSql = """
            SELECT IsActive
            FROM Products
            WHERE Id = @ProductId;
            """;

        const string countSalesSql = """
            SELECT COUNT(1)
            FROM SaleItems
            WHERE ProductId = @ProductId;
            """;

        const string deleteMovementsSql = """
            DELETE FROM StockMovements
            WHERE ProductId = @ProductId;
            """;

        const string deleteProductSql = """
            DELETE FROM Products
            WHERE Id = @ProductId;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var isActive = await conn.QuerySingleOrDefaultAsync<bool?>(getProductStateSql, new { ProductId = productId }, tx);
        if (!isActive.HasValue)
        {
            throw new BusinessException("Silinecek ürün bulunamadı.");
        }

        if (isActive.Value)
        {
            throw new BusinessException("Aktif bir ürün doğrudan kalıcı olarak silinemez. Önce pasife alınız.");
        }

        var salesCount = await conn.ExecuteScalarAsync<int>(countSalesSql, new { ProductId = productId }, tx);
        if (salesCount > 0)
        {
            throw new BusinessException(
                "Bu ürüne ait geçmiş satış fişi kayıtları bulunduğu için kasa ve fiş geçmişinin bozulmaması adına kalıcı olarak silinemez; yalnızca pasif durumda tutulabilir.");
        }

        await conn.ExecuteAsync(deleteMovementsSql, new { ProductId = productId }, tx);
        await conn.ExecuteAsync(deleteProductSql, new { ProductId = productId }, tx);

        tx.Commit();
    }

    public async Task AdjustStockAsync(int productId, int quantityDelta, IDbTransaction tx)
    {
        ArgumentNullException.ThrowIfNull(tx);

        var conn = tx.Connection ?? throw new InvalidOperationException("İşlem bağlantısı geçersiz.");

        const string updateSql = """
            UPDATE Products
            SET StockQuantity = StockQuantity + @QuantityDelta
            WHERE Id = @ProductId
              AND (StockQuantity + @QuantityDelta) >= 0;
            """;

        var affected = await conn.ExecuteAsync(updateSql, new
        {
            ProductId = productId,
            QuantityDelta = quantityDelta
        }, tx);

        if (affected > 0)
        {
            return;
        }

        const string checkSql = """
            SELECT Name, StockQuantity
            FROM Products
            WHERE Id = @ProductId;
            """;

        var current = await conn.QuerySingleOrDefaultAsync<ProductStockRow>(checkSql, new { ProductId = productId }, tx);
        if (current is null)
        {
            throw new BusinessException($"Ürün bulunamadı (Id: {productId}).");
        }

        throw new InsufficientStockException(current.Name, current.StockQuantity, Math.Abs(quantityDelta));
    }

    private static bool NamesMatch(string left, string right)
    {
        var a = left.Trim();
        var b = right.Trim();
        return TurkishCulture.CompareInfo.Compare(a, b, CompareOptions.IgnoreCase) == 0
            || string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Barcode))
        {
            throw new BusinessException("Barkod alanı boş olamaz.");
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new BusinessException("Ürün adı boş olamaz.");
        }

        if (product.CategoryId <= 0)
        {
            throw new BusinessException("Geçerli bir kategori seçilmelidir.");
        }

        if (product.PurchasePrice < 0m)
        {
            throw new BusinessException("Alış fiyatı negatif olamaz.");
        }

        if (product.SalePrice <= 0m)
        {
            throw new BusinessException("Satış fiyatı 0'dan büyük olmalıdır.");
        }

        if (product.StockQuantity < 0)
        {
            throw new BusinessException("Açılış stoğu negatif olamaz.");
        }

        if (product.MinStockLevel < 0)
        {
            throw new BusinessException("Kritik stok eşiği negatif olamaz.");
        }
    }

    private sealed class ProductCategoryStateRow
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool CategoryIsActive { get; set; }
    }

    private sealed class ProductStockRow
    {
        public string Name { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
    }
}
