using Kirtasiye.Core.Entities;

namespace Kirtasiye.Core.Interfaces;

public interface IStockService
{
    Task AddStockAsync(int productId, int quantity, string? note);
    Task AdjustStockAsync(int productId, int quantityDelta, string reason);
    Task<IReadOnlyList<StockMovement>> GetRecentMovementsAsync(int productId, int limit = 50);
}
