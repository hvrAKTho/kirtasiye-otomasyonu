using System.Data;
using Kirtasiye.Core.Entities;

namespace Kirtasiye.Core.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, IDbTransaction? tx = null);
    Task<Product?> GetByBarcodeAsync(string barcode, bool includeInactive = false);
    Task<bool> ExistsByBarcodeAsync(string barcode, int? excludeId = null);
    Task<IReadOnlyList<Product>> SearchAsync(string? keyword, int? categoryId = null, bool onlyLowStock = false, bool includeInactive = false);
    Task<IReadOnlyList<Product>> FindByNameAsync(string name, bool includeInactive = true, int? excludeId = null);
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync();
    Task<int> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeactivateAsync(int id);
    Task ActivateAsync(int id);
    Task<int> GetSalesCountAsync(int productId);
    Task ActivateProductAsync(int productId, bool activateParentCategory = false);
    Task DeletePermanentAsync(int productId);
    Task AdjustStockAsync(int productId, int quantityDelta, IDbTransaction tx);
}
