using Dapper;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Services;

public sealed class StockAlertService : IStockAlertService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public event Action? StockChanged;

    public StockAlertService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public void NotifyStockChanged()
    {
        StockChanged?.Invoke();
    }

    public async Task<int> GetLowStockCountAsync()
    {
        const string sql = """
            SELECT COUNT(1)
            FROM Products
            WHERE IsActive = 1 AND StockQuantity <= MinStockLevel;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        return await conn.ExecuteScalarAsync<int>(sql);
    }

    public async Task<IReadOnlyList<LowStockItemDto>> GetLowStockItemsAsync()
    {
        const string sql = """
            SELECT
                p.Id AS ProductId,
                p.Barcode,
                p.Name AS ProductName,
                c.Name AS CategoryName,
                p.StockQuantity,
                p.MinStockLevel
            FROM Products p
            INNER JOIN Categories c ON c.Id = p.CategoryId
            WHERE p.IsActive = 1 AND p.StockQuantity <= p.MinStockLevel
            ORDER BY p.StockQuantity ASC, p.Name ASC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<LowStockRow>(sql);
        return rows
            .Select(r => new LowStockItemDto(
                r.ProductId,
                r.Barcode,
                r.ProductName,
                r.CategoryName,
                r.StockQuantity,
                r.MinStockLevel))
            .ToList();
    }

    private sealed class LowStockRow
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }
    }
}
