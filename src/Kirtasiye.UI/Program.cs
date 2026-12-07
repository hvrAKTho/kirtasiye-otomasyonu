using Kirtasiye.Core.Interfaces;
using Kirtasiye.Data;
using Kirtasiye.Data.Database;
using Kirtasiye.Data.Repositories;
using Kirtasiye.Services;
using Kirtasiye.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace Kirtasiye.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        ConfigureServices(services);

        using var serviceProvider = services.BuildServiceProvider();
        DatabaseInitializer.EnsureCreated(serviceProvider.GetRequiredService<IDbConnectionFactory>());

        var mainForm = serviceProvider.GetRequiredService<MainForm>();
        Application.Run(mainForm);
    }

    internal static void ConfigureServices(IServiceCollection services)
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "kirtasiye.db");

        services.AddSingleton<IDbConnectionFactory>(_ => new SqliteConnectionFactory(dbPath));
        services.AddSingleton<ICurrentUserContext, DefaultUserContext>();
        services.AddSingleton<IStockAlertService, StockAlertService>();

        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<ISaleService, SaleService>();
        services.AddTransient<ICashReportService, CashReportService>();
        services.AddTransient<IStockService, StockService>();
        services.AddTransient<ICashExpenseService, CashExpenseService>();

        services.AddTransient<MainForm>();
        services.AddTransient<PosForm>();
        services.AddTransient<ProductListForm>();
        services.AddTransient<ProductEditForm>();
        services.AddTransient<CategoryForm>();
        services.AddTransient<StockEntryForm>();
        services.AddTransient<DailyReportForm>();
    }
}
