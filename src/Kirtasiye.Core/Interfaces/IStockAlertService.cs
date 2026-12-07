using Kirtasiye.Core.DTOs;

namespace Kirtasiye.Core.Interfaces;

public interface IStockAlertService
{
    event Action? StockChanged;
    void NotifyStockChanged();
    Task<int> GetLowStockCountAsync();
    Task<IReadOnlyList<LowStockItemDto>> GetLowStockItemsAsync();
}
