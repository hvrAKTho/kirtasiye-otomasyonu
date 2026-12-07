using Kirtasiye.Core.Entities;

namespace Kirtasiye.Core.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(bool includeInactive = false);
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> GetByNameAsync(string name, bool includeInactive = true);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    Task<int> AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeactivateAsync(int id);
    Task ActivateAsync(int id);
    Task<(int ActiveProducts, int PassiveProducts, int SoldProducts)> GetCategoryUsageAsync(int categoryId);
    Task DeactivateWithProductsAsync(int categoryId);
    Task ActivateCategoryAsync(int categoryId, bool activateProducts);
    Task DeletePermanentAsync(int categoryId, bool deleteUnsoldPassiveProducts);
}
