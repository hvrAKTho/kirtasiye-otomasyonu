using Dapper;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Services;

public sealed class StockService : IStockService
{
    private const int DefaultMovementLimit = 50;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IStockAlertService _stockAlertService;

    public StockService(IDbConnectionFactory connectionFactory, IStockAlertService stockAlertService)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _stockAlertService = stockAlertService ?? throw new ArgumentNullException(nameof(stockAlertService));
    }

    public async Task AddStockAsync(int productId, int quantity, string? note)
    {
        if (productId <= 0)
        {
            throw new BusinessException("Geçerli bir ürün seçilmelidir.");
        }

        if (quantity <= 0)
        {
            throw new BusinessException("Stok giriş miktarı 0'dan büyük olmalıdır.");
        }

        var now = DateTime.Now;
        var cleanedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        const string getProductSql = """
            SELECT Id, StockQuantity, IsActive
            FROM Products
            WHERE Id = @ProductId;
            """;

        const string addStockSql = """
            UPDATE Products
            SET StockQuantity = StockQuantity + @Quantity
            WHERE Id = @ProductId AND IsActive = 1;
            """;

        const string insertMovementSql = """
            INSERT INTO StockMovements (ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt)
            VALUES (@ProductId, @MovementType, @QuantityChange, @ReferenceId, @Note, @CreatedAt);
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var product = await conn.QuerySingleOrDefaultAsync<ProductStockStateRow>(
            getProductSql,
            new { ProductId = productId },
            tx);

        if (product is null)
        {
            throw new BusinessException($"Ürün bulunamadı (Id: {productId}).");
        }

        if (!product.IsActive)
        {
            throw new BusinessException("Pasif durumdaki bir ürüne stok girişi yapılamaz.");
        }

        var affected = await conn.ExecuteAsync(addStockSql, new
        {
            ProductId = productId,
            Quantity = quantity
        }, tx);

        if (affected == 0)
        {
            throw new BusinessException($"Ürün bulunamadı veya pasif durumda (Id: {productId}).");
        }

        await conn.ExecuteAsync(insertMovementSql, new
        {
            ProductId = productId,
            MovementType = StockMovementType.In.ToString(),
            QuantityChange = quantity,
            ReferenceId = (int?)null,
            Note = cleanedNote,
            CreatedAt = now
        }, tx);

        tx.Commit();
        _stockAlertService.NotifyStockChanged();
    }

    public async Task AdjustStockAsync(int productId, int quantityDelta, string reason)
    {
        if (productId <= 0)
        {
            throw new BusinessException("Geçerli bir ürün seçilmelidir.");
        }

        if (quantityDelta == 0)
        {
            throw new BusinessException("Düzeltme miktarı 0 olamaz.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new BusinessException("Stok düzeltme nedeni boş bırakılamaz.");
        }

        var now = DateTime.Now;
        var cleanedReason = reason.Trim();

        const string getProductSql = """
            SELECT Id, StockQuantity, IsActive
            FROM Products
            WHERE Id = @ProductId;
            """;

        const string adjustStockSql = """
            UPDATE Products
            SET StockQuantity = StockQuantity + @QuantityDelta
            WHERE Id = @ProductId
              AND IsActive = 1
              AND (StockQuantity + @QuantityDelta) >= 0;
            """;

        const string insertMovementSql = """
            INSERT INTO StockMovements (ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt)
            VALUES (@ProductId, @MovementType, @QuantityChange, @ReferenceId, @Note, @CreatedAt);
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        var product = await conn.QuerySingleOrDefaultAsync<ProductStockStateRow>(
            getProductSql,
            new { ProductId = productId },
            tx);

        if (product is null)
        {
            throw new BusinessException($"Ürün bulunamadı (Id: {productId}).");
        }

        if (!product.IsActive)
        {
            throw new BusinessException("Pasif durumdaki bir ürün için stok düzeltmesi yapılamaz.");
        }

        if ((long)product.StockQuantity + quantityDelta < 0)
        {
            throw new BusinessException("Stok miktarı sıfırın altına düşürülemez.");
        }

        var affected = await conn.ExecuteAsync(adjustStockSql, new
        {
            ProductId = productId,
            QuantityDelta = quantityDelta
        }, tx);

        if (affected == 0)
        {
            throw new BusinessException("Stok miktarı sıfırın altına düşürülemez.");
        }

        await conn.ExecuteAsync(insertMovementSql, new
        {
            ProductId = productId,
            MovementType = StockMovementType.Adjustment.ToString(),
            QuantityChange = quantityDelta,
            ReferenceId = (int?)null,
            Note = cleanedReason,
            CreatedAt = now
        }, tx);

        tx.Commit();
        _stockAlertService.NotifyStockChanged();
    }

    public async Task<IReadOnlyList<StockMovement>> GetRecentMovementsAsync(int productId, int limit = 50)
    {
        if (productId <= 0)
        {
            return [];
        }

        var effectiveLimit = limit <= 0 ? DefaultMovementLimit : limit;

        const string sql = """
            SELECT Id, ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt
            FROM StockMovements
            WHERE ProductId = @ProductId
            ORDER BY CreatedAt DESC, Id DESC
            LIMIT @Limit;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<StockMovement>(sql, new
        {
            ProductId = productId,
            Limit = effectiveLimit
        });

        return rows.ToList();
    }

    private sealed class ProductStockStateRow
    {
        public int Id { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
    }
}
