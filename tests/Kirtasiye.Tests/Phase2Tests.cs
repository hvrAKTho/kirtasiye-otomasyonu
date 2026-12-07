using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Dapper;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;
using Kirtasiye.Data;
using Kirtasiye.Data.Database;
using Kirtasiye.Data.Repositories;
using Kirtasiye.Services;
using Kirtasiye.UI;
using Kirtasiye.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace Kirtasiye.Tests;

public sealed class Phase2Tests : IDisposable
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly IDbConnection _keepAliveConnection;

    public Phase2Tests()
    {
        var dbName = $"kirtasiye_faz2_{Guid.NewGuid():N}";
        var connectionString = $"Data Source=file:{dbName}?mode=memory&cache=shared;Foreign Keys=True;";
        _connectionFactory = new SqliteConnectionFactory(connectionString);
        _keepAliveConnection = _connectionFactory.CreateOpenConnection();
        DatabaseInitializer.EnsureCreated(_connectionFactory);
    }

    public void Dispose()
    {
        _keepAliveConnection.Dispose();
    }

    [Fact]
    public async Task DatabaseInitializer_EnsureCreated_SeedsCategoriesAndHashedAdmin_AndIsIdempotent()
    {
        // İkinci çağrı mükerrer kayıt hatası fırlatmamalıdır.
        DatabaseInitializer.EnsureCreated(_connectionFactory);

        using var conn = _connectionFactory.CreateOpenConnection();
        var categories = (await conn.QueryAsync<Category>(
            "SELECT Id, Name, IsActive FROM Categories ORDER BY Id ASC;")).ToList();

        Assert.Equal(5, categories.Count);
        Assert.Equal(
            new[] { "Kalem", "Defter", "Kağıt", "Dosyalama", "Boya" },
            categories.Select(c => c.Name).ToArray());
        Assert.All(categories, c => Assert.True(c.IsActive));

        var admin = await conn.QuerySingleOrDefaultAsync<User>(
            "SELECT Id, Username, PasswordHash, FullName, Role, IsActive FROM Users WHERE Username = 'admin';");

        Assert.NotNull(admin);
        Assert.Equal("Sistem Yöneticisi", admin.FullName);
        Assert.Equal(Kirtasiye.Core.Enums.UserRole.Admin, admin.Role);
        Assert.True(admin.IsActive);

        var expectedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("admin123"))).ToLowerInvariant();
        Assert.Equal(expectedHash, admin.PasswordHash);
        Assert.NotEqual("admin123", admin.PasswordHash);
    }

    [Fact]
    public async Task CategoryRepository_Crud_CaseInsensitiveExists_AndSoftDelete()
    {
        var repo = new CategoryRepository(_connectionFactory);

        // Türkçe büyük/küçük harf duyarsız kontrol
        Assert.True(await repo.ExistsByNameAsync("KAĞIT"));
        Assert.True(await repo.ExistsByNameAsync("kalem"));

        var newId = await repo.AddAsync(new Category { Name = "Silgi", IsActive = true });
        Assert.True(newId > 0);
        Assert.True(await repo.ExistsByNameAsync("silgi"));
        Assert.False(await repo.ExistsByNameAsync("silgi", excludeId: newId));

        var loaded = await repo.GetByIdAsync(newId);
        Assert.NotNull(loaded);
        Assert.Equal("Silgi", loaded.Name);

        await repo.UpdateAsync(new Category { Id = newId, Name = "Silgi ve Kalemtıraş", IsActive = true });
        var updated = await repo.GetByIdAsync(newId);
        Assert.NotNull(updated);
        Assert.Equal("Silgi ve Kalemtıraş", updated.Name);

        await repo.DeactivateAsync(newId);
        var activeCategories = await repo.GetAllAsync(includeInactive: false);
        Assert.DoesNotContain(activeCategories, c => c.Id == newId);

        var allCategories = await repo.GetAllAsync(includeInactive: true);
        var deactivated = Assert.Single(allCategories, c => c.Id == newId);
        Assert.False(deactivated.IsActive);
    }

    [Fact]
    public async Task ProductRepository_Crud_StockIntegrity_Search_AndBarcodeCheck()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);

        var categories = await categoryRepo.GetAllAsync();
        var kalemCategory = Assert.Single(categories, c => c.Name == "Kalem");
        var defterCategory = Assert.Single(categories, c => c.Name == "Defter");

        // AddAsync açılış stoğu 0 verildiğinde 0 ile açmalıdır.
        var productId = await productRepo.AddAsync(new Product
        {
            Barcode = "8691111222333",
            Name = "Uçlu Kalem 0.7",
            CategoryId = kalemCategory.Id,
            PurchasePrice = 15.50m,
            SalePrice = 30.00m,
            StockQuantity = 0,
            MinStockLevel = 5
        });

        var created = await productRepo.GetByIdAsync(productId);
        Assert.NotNull(created);
        Assert.Equal(0, created.StockQuantity);
        Assert.Equal("Kalem", created.CategoryName);

        // Transaction içinde stok artırma ve yetersiz stok kontrolü
        using (var conn = _connectionFactory.CreateOpenConnection())
        using (var tx = conn.BeginTransaction())
        {
            await productRepo.AdjustStockAsync(productId, 12, tx);
            await Assert.ThrowsAsync<InsufficientStockException>(() =>
                productRepo.AdjustStockAsync(productId, -20, tx));
            tx.Commit();
        }

        // UpdateAsync StockQuantity sütununa kesinlikle dokunmamalıdır.
        await productRepo.UpdateAsync(new Product
        {
            Id = productId,
            Barcode = "8691111222333",
            Name = "Uçlu Kalem 0.7 mm",
            CategoryId = defterCategory.Id,
            PurchasePrice = 16.00m,
            SalePrice = 35.00m,
            StockQuantity = 0,
            MinStockLevel = 15
        });

        var afterUpdate = await productRepo.GetByIdAsync(productId);
        Assert.NotNull(afterUpdate);
        Assert.Equal(12, afterUpdate.StockQuantity);
        Assert.Equal("Defter", afterUpdate.CategoryName);
        Assert.Equal("Uçlu Kalem 0.7 mm", afterUpdate.Name);

        // Arama ve kritik stok filtresi (12 <= 15 olduğundan kritik stokta görünmeli)
        var lowStockResults = await productRepo.SearchAsync("Uçlu", defterCategory.Id, onlyLowStock: true);
        Assert.Single(lowStockResults);

        var wrongCategoryResults = await productRepo.SearchAsync("Uçlu", kalemCategory.Id, onlyLowStock: false);
        Assert.Empty(wrongCategoryResults);

        // Soft-delete sonrası arama sonuçlarında görünmemeli ama ExistsByBarcodeAsync true dönmelidir.
        await productRepo.DeactivateAsync(productId);
        var activeSearch = await productRepo.SearchAsync("8691111222333");
        Assert.Empty(activeSearch);
        Assert.True(await productRepo.ExistsByBarcodeAsync("8691111222333"));
        Assert.False(await productRepo.ExistsByBarcodeAsync("8691111222333", excludeId: productId));
    }

    [Fact]
    public void DI_Registrations_ResolveAllPhase2RepositoriesAndForms()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IDbConnectionFactory>(_connectionFactory);
        services.AddSingleton<ICurrentUserContext, DefaultUserContext>();
        services.AddSingleton<IStockAlertService, StockAlertService>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<ISaleService, SaleService>();
        services.AddTransient<ICashReportService, CashReportService>();
        services.AddTransient<MainForm>();
        services.AddTransient<ProductListForm>();
        services.AddTransient<ProductEditForm>();
        services.AddTransient<CategoryForm>();

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICategoryRepository>());
        Assert.NotNull(provider.GetRequiredService<IProductRepository>());

        using var mainForm = provider.GetRequiredService<MainForm>();
        using var listForm = provider.GetRequiredService<ProductListForm>();
        using var editForm = provider.GetRequiredService<ProductEditForm>();
        using var categoryForm = provider.GetRequiredService<CategoryForm>();

        Assert.NotNull(mainForm);
        Assert.NotNull(editForm);
        Assert.NotNull(categoryForm);

        listForm.SetInitialLowStockOnly(true);
        var chkLowStock = Assert.IsType<CheckBox>(
            Assert.Single(listForm.Controls.Find("chkLowStock", true)));
        Assert.True(chkLowStock.Checked);
    }

    [Fact]
    public async Task CategoryRepository_GetByName_TurkishCaseInsensitive_AndActivate()
    {
        var repo = new CategoryRepository(_connectionFactory);

        var trCatId = await repo.AddAsync(new Category { Name = "İnce Şeffaf Dosya", IsActive = true });
        var matchedTurkish = await repo.GetByNameAsync("İNCE ŞEFFAF DOSYA", includeInactive: false);
        Assert.NotNull(matchedTurkish);
        Assert.Equal(trCatId, matchedTurkish.Id);

        var kagit = await repo.GetByNameAsync("KAĞIT", includeInactive: false);
        Assert.NotNull(kagit);

        await repo.DeactivateAsync(kagit.Id);

        Assert.Null(await repo.GetByNameAsync("KAĞIT", includeInactive: false));
        var passiveKagit = await repo.GetByNameAsync("KAĞIT", includeInactive: true);
        Assert.NotNull(passiveKagit);
        Assert.False(passiveKagit.IsActive);

        await repo.ActivateAsync(kagit.Id);

        var reactivated = await repo.GetByNameAsync("kağıt", includeInactive: false);
        Assert.NotNull(reactivated);
        Assert.True(reactivated.IsActive);
    }

    [Fact]
    public async Task ProductRepository_Activate_IncludeInactiveSearch_AndFindByNameTurkish()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);
        var stockAlert = new StockAlertService(_connectionFactory);

        var kalemCategory = Assert.Single(await categoryRepo.GetAllAsync(), c => c.Name == "Kalem");
        var defterCategory = Assert.Single(await categoryRepo.GetAllAsync(), c => c.Name == "Defter");

        var productId = await productRepo.AddAsync(new Product
        {
            Barcode = "8695555666777",
            Name = "İnce Uçlu Keçeli Kalem",
            CategoryId = kalemCategory.Id,
            PurchasePrice = 10.00m,
            SalePrice = 25.00m,
            MinStockLevel = 10
        });

        using (var conn = _connectionFactory.CreateOpenConnection())
        using (var tx = conn.BeginTransaction())
        {
            await productRepo.AdjustStockAsync(productId, 7, tx);
            tx.Commit();
        }

        Assert.Equal(1, await stockAlert.GetLowStockCountAsync());

        await productRepo.DeactivateAsync(productId);

        // Pasif ürün varsayılan aramada görünmemeli ve kritik stok sayacına dahil edilmemeli
        Assert.Empty(await productRepo.SearchAsync("Keçeli", includeInactive: false));
        Assert.Equal(0, await stockAlert.GetLowStockCountAsync());

        // includeInactive: true ile pasif ürün listelenebilmeli
        var withInactive = await productRepo.SearchAsync("Keçeli", includeInactive: true);
        var passiveProduct = Assert.Single(withInactive);
        Assert.False(passiveProduct.IsActive);

        // Türkçe büyük/küçük harf duyarsız isim araması pasif ürünü bulmalı
        var nameMatches = await productRepo.FindByNameAsync("İNCE UÇLU KEÇELİ KALEM", includeInactive: true);
        Assert.Single(nameMatches, p => p.Id == productId && !p.IsActive);

        // Yeni barkod ve fiyatlarla güncellenip yeniden aktifleştirildiğinde mevcut stok (7) korunmalıdır
        await productRepo.UpdateAsync(new Product
        {
            Id = productId,
            Barcode = "8695555666888",
            Name = "İnce Uçlu Keçeli Kalem",
            CategoryId = defterCategory.Id,
            PurchasePrice = 12.00m,
            SalePrice = 30.00m,
            MinStockLevel = 10
        });
        await productRepo.ActivateAsync(productId);

        var reactivated = await productRepo.GetByIdAsync(productId);
        Assert.NotNull(reactivated);
        Assert.True(reactivated.IsActive);
        Assert.Equal(7, reactivated.StockQuantity);
        Assert.Equal("8695555666888", reactivated.Barcode);
        Assert.Equal("Defter", reactivated.CategoryName);
        Assert.Equal(1, await stockAlert.GetLowStockCountAsync());
    }

    [Fact]
    public void ProductEditForm_LiveMarginLabel_UpdatesForProfitZeroAndLoss()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IDbConnectionFactory>(_connectionFactory);
        services.AddSingleton<IStockAlertService, StockAlertService>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<ProductEditForm>();
        services.AddTransient<CategoryForm>();
        using var provider = services.BuildServiceProvider();

        using var form = provider.GetRequiredService<ProductEditForm>();

        var nudPurchase = Assert.IsType<NumericUpDown>(
            Assert.Single(form.Controls.Find("nudPurchasePrice", true)));
        var nudSale = Assert.IsType<NumericUpDown>(
            Assert.Single(form.Controls.Find("nudSalePrice", true)));
        var lblMargin = Assert.IsType<Label>(
            Assert.Single(form.Controls.Find("lblMarginInfo", true)));

        // Kârlı durum: Alış 20, Satış 35 -> +15,00 TL
        nudPurchase.Value = 20.00m;
        nudSale.Value = 35.00m;
        Assert.Contains("Birim Kâr: +15,00 TL", lblMargin.Text);
        Assert.Equal(Color.FromArgb(21, 128, 61), lblMargin.ForeColor);

        // Eşit durum: Alış 25, Satış 25 -> 0,00 TL
        nudPurchase.Value = 25.00m;
        nudSale.Value = 25.00m;
        Assert.Contains("0,00 TL", lblMargin.Text);
        Assert.Equal(Color.FromArgb(217, 119, 6), lblMargin.ForeColor);

        // Zararına durum: Alış 30, Satış 22 -> -8,00 TL zarar, kırmızı kalın
        nudPurchase.Value = 30.00m;
        nudSale.Value = 22.00m;
        Assert.Contains("DİKKAT", lblMargin.Text);
        Assert.Contains("zarar", lblMargin.Text);
        Assert.Equal(Color.FromArgb(220, 38, 38), lblMargin.ForeColor);
        Assert.True(lblMargin.Font.Bold);
    }

    [Fact]
    public void Forms_IncludeSoftDeleteControls()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);
        var stockAlert = new StockAlertService(_connectionFactory);

        var services = new ServiceCollection();
        services.AddSingleton<IDbConnectionFactory>(_connectionFactory);
        services.AddSingleton<ICategoryRepository>(categoryRepo);
        services.AddSingleton<IProductRepository>(productRepo);
        services.AddSingleton<IStockAlertService>(stockAlert);
        services.AddTransient<CategoryForm>();
        services.AddTransient<ProductListForm>();
        services.AddTransient<ProductEditForm>();
        using var provider = services.BuildServiceProvider();

        using var categoryForm = provider.GetRequiredService<CategoryForm>();
        Assert.IsType<CheckBox>(Assert.Single(categoryForm.Controls.Find("chkShowInactive", true)));
        Assert.IsType<Button>(Assert.Single(categoryForm.Controls.Find("btnActivate", true)));

        using var productListForm = provider.GetRequiredService<ProductListForm>();
        Assert.IsType<CheckBox>(Assert.Single(productListForm.Controls.Find("chkShowInactive", true)));
        Assert.IsType<Button>(Assert.Single(productListForm.Controls.Find("btnActivate", true)));
        var grid = Assert.IsType<DataGridView>(Assert.Single(productListForm.Controls.Find("dgvProducts", true)));
        Assert.True(grid.Columns.Contains("colIsActive"));
    }

    [Fact]
    public async Task CategoryRepository_RelationalLifecycle_DeactivateActivateAndPermanentDelete()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);
        var stockAlert = new StockAlertService(_connectionFactory);
        var saleService = new SaleService(_connectionFactory, stockAlert);

        var catId = await categoryRepo.AddAsync(new Category { Name = "Özel Kırtasiye", IsActive = true });
        var p1Id = await productRepo.AddAsync(new Product
        {
            Barcode = "8697000000001",
            Name = "Silinebilir Jel Kalem",
            CategoryId = catId,
            PurchasePrice = 10m,
            SalePrice = 20m,
            StockQuantity = 5,
            MinStockLevel = 3
        });

        var usageBefore = await categoryRepo.GetCategoryUsageAsync(catId);
        Assert.Equal((1, 0, 0), usageBefore);

        // Kategoriyi bağlı ürünleriyle birlikte pasife alma
        await categoryRepo.DeactivateWithProductsAsync(catId);
        var catAfterDeactivate = await categoryRepo.GetByIdAsync(catId);
        var prodAfterDeactivate = await productRepo.GetByIdAsync(p1Id);
        Assert.NotNull(catAfterDeactivate);
        Assert.NotNull(prodAfterDeactivate);
        Assert.False(catAfterDeactivate.IsActive);
        Assert.False(prodAfterDeactivate.IsActive);

        // Yalnızca kategoriyi aktifleştir -> ürün pasif kalır
        await categoryRepo.ActivateCategoryAsync(catId, activateProducts: false);
        Assert.True((await categoryRepo.GetByIdAsync(catId))!.IsActive);
        Assert.False((await productRepo.GetByIdAsync(p1Id))!.IsActive);

        // Tekrar pasife çekip ürünlerle birlikte aktifleştir
        await categoryRepo.DeactivateWithProductsAsync(catId);
        await categoryRepo.ActivateCategoryAsync(catId, activateProducts: true);
        Assert.True((await categoryRepo.GetByIdAsync(catId))!.IsActive);
        Assert.True((await productRepo.GetByIdAsync(p1Id))!.IsActive);

        // Satış yapılmamış pasif kategori + pasif ürün + StockMovements kalıcı silinebilmeli
        await categoryRepo.DeactivateWithProductsAsync(catId);
        await categoryRepo.DeletePermanentAsync(catId, deleteUnsoldPassiveProducts: true);
        Assert.Null(await categoryRepo.GetByIdAsync(catId));
        Assert.Null(await productRepo.GetByIdAsync(p1Id));

        // Satış fişi bulunan kategoride kalıcı silme BusinessException fırlatmalı
        var soldCatId = await categoryRepo.AddAsync(new Category { Name = "Satılmış Kategori", IsActive = true });
        var soldProdId = await productRepo.AddAsync(new Product
        {
            Barcode = "8697000000002",
            Name = "Satılmış Defter",
            CategoryId = soldCatId,
            PurchasePrice = 15m,
            SalePrice = 30m,
            StockQuantity = 4,
            MinStockLevel = 2
        });

        await saleService.CompleteSaleAsync(new SaleRequest(
            [new SaleCartItem(soldProdId, 1)],
            PaymentType.Cash,
            30m,
            0m));

        await categoryRepo.DeactivateWithProductsAsync(soldCatId);
        var soldUsage = await categoryRepo.GetCategoryUsageAsync(soldCatId);
        Assert.Equal((0, 1, 1), soldUsage);

        await Assert.ThrowsAsync<BusinessException>(() =>
            categoryRepo.DeletePermanentAsync(soldCatId, deleteUnsoldPassiveProducts: true));
    }

    [Fact]
    public async Task ProductRepository_OpeningStock_ParentCategoryGuard_AndPermanentDelete()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);
        var stockAlert = new StockAlertService(_connectionFactory);
        var saleService = new SaleService(_connectionFactory, stockAlert);

        var catId = await categoryRepo.AddAsync(new Category { Name = "İlişkisel Test", IsActive = true });

        // 1) Açılış stoğu > 0 ise Products.StockQuantity = 15 ve StockMovements 'In' kaydı oluşmalı
        var unsoldProductId = await productRepo.AddAsync(new Product
        {
            Barcode = "8698000000001",
            Name = "Açılış Stoklu Cetvel",
            CategoryId = catId,
            PurchasePrice = 5m,
            SalePrice = 12m,
            StockQuantity = 15,
            MinStockLevel = 5
        });

        var created = await productRepo.GetByIdAsync(unsoldProductId);
        Assert.NotNull(created);
        Assert.Equal(15, created.StockQuantity);

        using (var conn = _connectionFactory.CreateOpenConnection())
        {
            var movement = await conn.QuerySingleOrDefaultAsync<(string MovementType, int QuantityChange, string Note)>(
                "SELECT MovementType, QuantityChange, Note FROM StockMovements WHERE ProductId = @ProductId;",
                new { ProductId = unsoldProductId });
            Assert.Equal("In", movement.MovementType);
            Assert.Equal(15, movement.QuantityChange);
            Assert.Equal("İlk Açılış Stoğu", movement.Note);
        }

        // 2) Aktif ürün doğrudan kalıcı silinemez
        await Assert.ThrowsAsync<BusinessException>(() => productRepo.DeletePermanentAsync(unsoldProductId));

        // 3) Pasif ve satılmamış ürün StockMovements ile birlikte kalıcı silinir
        await productRepo.DeactivateAsync(unsoldProductId);
        await productRepo.DeletePermanentAsync(unsoldProductId);
        Assert.Null(await productRepo.GetByIdAsync(unsoldProductId));

        // 4) Satış kaydı bulunan pasif ürün kalıcı silinemez
        var soldProductId = await productRepo.AddAsync(new Product
        {
            Barcode = "8698000000002",
            Name = "Satılmış Kalem",
            CategoryId = catId,
            PurchasePrice = 8m,
            SalePrice = 20m,
            StockQuantity = 5,
            MinStockLevel = 2
        });

        await saleService.CompleteSaleAsync(new SaleRequest(
            [new SaleCartItem(soldProductId, 1)],
            PaymentType.Card,
            0m,
            0m));

        Assert.Equal(1, await productRepo.GetSalesCountAsync(soldProductId));
        await productRepo.DeactivateAsync(soldProductId);
        await Assert.ThrowsAsync<BusinessException>(() => productRepo.DeletePermanentAsync(soldProductId));

        // 5) Bağlı kategorisi pasif olan üründe parent koruması
        await categoryRepo.DeactivateWithProductsAsync(catId);
        await Assert.ThrowsAsync<BusinessException>(() =>
            productRepo.ActivateProductAsync(soldProductId, activateParentCategory: false));

        await productRepo.ActivateProductAsync(soldProductId, activateParentCategory: true);
        Assert.True((await categoryRepo.GetByIdAsync(catId))!.IsActive);
        Assert.True((await productRepo.GetByIdAsync(soldProductId))!.IsActive);
    }

    [Fact]
    public void ProductEditForm_OpeningStockAndQuickAddCategoryControls_WorkByMode()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IDbConnectionFactory>(_connectionFactory);
        services.AddSingleton<IStockAlertService, StockAlertService>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<ProductEditForm>();
        services.AddTransient<CategoryForm>();
        using var provider = services.BuildServiceProvider();

        using var form = provider.GetRequiredService<ProductEditForm>();

        var nudInitialStock = Assert.IsType<NumericUpDown>(
            Assert.Single(form.Controls.Find("nudInitialStock", true)));
        Assert.IsType<Button>(Assert.Single(form.Controls.Find("btnAddCategory", true)));

        form.ConfigureForNew();
        Assert.True(nudInitialStock.Enabled);
        Assert.Equal(0m, nudInitialStock.Value);

        form.ConfigureForEdit(new Product
        {
            Id = 1,
            Barcode = "8690000000001",
            Name = "Test Ürün",
            CategoryId = 1,
            PurchasePrice = 10m,
            SalePrice = 20m,
            StockQuantity = 24,
            MinStockLevel = 5
        });

        Assert.False(nudInitialStock.Enabled);
        Assert.Equal(24m, nudInitialStock.Value);
    }

    [Fact]
    public async Task CategoryRepository_GetAll_ComputesVarietyAndStockCountsInSingleQuery()
    {
        var categoryRepo = new CategoryRepository(_connectionFactory);
        var productRepo = new ProductRepository(_connectionFactory);
        var stockAlert = new StockAlertService(_connectionFactory);

        var mixedCatId = await categoryRepo.AddAsync(new Category { Name = "Çeşit Testi", IsActive = true });
        var singleCatId = await categoryRepo.AddAsync(new Category { Name = "Tekli Test", IsActive = true });

        await productRepo.AddAsync(new Product
        {
            Barcode = "8699100000001",
            Name = "Aktif Ürün 1",
            CategoryId = mixedCatId,
            PurchasePrice = 5m,
            SalePrice = 10m,
            StockQuantity = 12,
            MinStockLevel = 3
        });

        await productRepo.AddAsync(new Product
        {
            Barcode = "8699100000002",
            Name = "Aktif Ürün 2",
            CategoryId = mixedCatId,
            PurchasePrice = 8m,
            SalePrice = 15m,
            StockQuantity = 8,
            MinStockLevel = 3
        });

        var passiveProdId = await productRepo.AddAsync(new Product
        {
            Barcode = "8699100000003",
            Name = "Pasif Ürün 1",
            CategoryId = mixedCatId,
            PurchasePrice = 4m,
            SalePrice = 9m,
            StockQuantity = 100,
            MinStockLevel = 3
        });
        await productRepo.DeactivateAsync(passiveProdId);

        await productRepo.AddAsync(new Product
        {
            Barcode = "8699100000004",
            Name = "Tekli Aktif Ürün",
            CategoryId = singleCatId,
            PurchasePrice = 10m,
            SalePrice = 20m,
            StockQuantity = 6,
            MinStockLevel = 2
        });

        var activeCategories = await categoryRepo.GetAllAsync(includeInactive: false);
        var mixed = Assert.Single(activeCategories, c => c.Id == mixedCatId);
        Assert.Equal("Çeşit Testi", mixed.Name);
        Assert.Equal(2, mixed.ActiveProductCount);
        Assert.Equal(1, mixed.PassiveProductCount);
        Assert.Equal(20, mixed.TotalStockQuantity); // Pasif ürünün 100 stoğu toplama dahil edilmemeli
        Assert.Equal("2 çeşit (+1 pasif)", mixed.VarietyDisplayText);

        var single = Assert.Single(activeCategories, c => c.Id == singleCatId);
        Assert.Equal("Tekli Test", single.Name);
        Assert.Equal(1, single.ActiveProductCount);
        Assert.Equal(0, single.PassiveProductCount);
        Assert.Equal(6, single.TotalStockQuantity);
        Assert.Equal("1 çeşit", single.VarietyDisplayText);

        // Kategori ürünleriyle pasife alındığında VarietyDisplayText: "0 aktif (3 pasif çeşit)"
        await categoryRepo.DeactivateWithProductsAsync(mixedCatId);
        var allCategories = await categoryRepo.GetAllAsync(includeInactive: true);
        var passiveCat = Assert.Single(allCategories, c => c.Id == mixedCatId);
        Assert.False(passiveCat.IsActive);
        Assert.Equal(0, passiveCat.ActiveProductCount);
        Assert.Equal(3, passiveCat.PassiveProductCount);
        Assert.Equal(0, passiveCat.TotalStockQuantity);
        Assert.Equal("0 aktif (3 pasif çeşit)", passiveCat.VarietyDisplayText);

        // CategoryForm üzerinde yeni sütunlar ve özet etiketi bulunmalıdır
        using var categoryForm = new CategoryForm(categoryRepo, stockAlert);
        var grid = Assert.IsType<DataGridView>(Assert.Single(categoryForm.Controls.Find("dgvCategories", true)));
        Assert.True(grid.Columns.Contains("colVariety"));
        Assert.True(grid.Columns.Contains("colTotalStock"));
        Assert.IsType<Label>(Assert.Single(categoryForm.Controls.Find("lblSummary", true)));
    }
}
