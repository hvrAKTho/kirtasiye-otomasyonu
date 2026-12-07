using System.Data;
using System.Windows.Forms;
using Dapper;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Data;
using Kirtasiye.Data.Database;
using Kirtasiye.Services;
using Kirtasiye.UI.Helpers;

namespace Kirtasiye.Tests;

public sealed class Phase1SmokeTests : IDisposable
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly IDbConnection _keepAliveConnection;

    public Phase1SmokeTests()
    {
        var dbName = $"kirtasiye_test_{Guid.NewGuid():N}";
        var connectionString = $"Data Source=file:{dbName}?mode=memory&cache=shared;Foreign Keys=True;";
        _connectionFactory = new SqliteConnectionFactory(connectionString);
        _keepAliveConnection = _connectionFactory.CreateOpenConnection();
        DatabaseInitializer.Initialize(_connectionFactory);
    }

    public void Dispose()
    {
        _keepAliveConnection.Dispose();
    }

    [Fact]
    public async Task CompleteSale_ReturnAndDailyReport_WorkEndToEnd()
    {
        var stockAlert = new StockAlertService(_connectionFactory);
        var stockChangedCount = 0;
        stockAlert.StockChanged += () => stockChangedCount++;

        var saleService = new SaleService(_connectionFactory, stockAlert);
        var reportService = new CashReportService(_connectionFactory);

        int productId;
        using (var conn = _connectionFactory.CreateOpenConnection())
        {
            var categoryId = await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Categories (Name, IsActive) VALUES (@Name, 1); SELECT last_insert_rowid();",
                new { Name = "Defterler" });

            productId = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO Products (Barcode, Name, CategoryId, PurchasePrice, SalePrice, StockQuantity, MinStockLevel, IsActive, CreatedAt)
                VALUES (@Barcode, @Name, @CategoryId, @PurchasePrice, @SalePrice, @StockQuantity, @MinStockLevel, 1, @CreatedAt);
                SELECT last_insert_rowid();
                """,
                new
                {
                    Barcode = "8690000000011",
                    Name = "A4 Çizgili Defter",
                    CategoryId = categoryId,
                    PurchasePrice = 20.00m,
                    SalePrice = 50.00m,
                    StockQuantity = 10,
                    MinStockLevel = 5,
                    CreatedAt = DateTime.Now
                });
        }

        // Aynı ürünün iki ayrı satırda gönderilmesi toplam stok kontrolünü aşamamalıdır (6 + 5 = 11 > 10)
        await Assert.ThrowsAsync<InsufficientStockException>(() =>
            saleService.CompleteSaleAsync(new SaleRequest(
                [new SaleCartItem(productId, 6), new SaleCartItem(productId, 5)],
                PaymentType.Card,
                0m,
                0m)));

        // Kartla 4 adet satış + 20 TL indirim (Brüt 200 -> Net 180)
        var saleResult = await saleService.CompleteSaleAsync(new SaleRequest(
            [new SaleCartItem(productId, 2), new SaleCartItem(productId, 2)],
            PaymentType.Card,
            20.00m,
            0m));

        Assert.Equal(180.00m, saleResult.NetAmount);
        Assert.Equal(0m, saleResult.ChangeAmount);
        Assert.Equal(1, stockChangedCount);

        var detail = await saleService.GetSaleByReceiptNoAsync(saleResult.ReceiptNo);
        Assert.NotNull(detail);
        Assert.Single(detail.Items);
        Assert.Equal(4, detail.Items[0].RemainingQuantity);

        // Negatif SaleOut stok hareketini ve kalan stoğu doğrula
        using (var conn = _connectionFactory.CreateOpenConnection())
        {
            var currentStock = await conn.ExecuteScalarAsync<int>(
                "SELECT StockQuantity FROM Products WHERE Id = @Id;",
                new { Id = productId });
            Assert.Equal(6, currentStock);

            var movementQty = await conn.ExecuteScalarAsync<int>(
                "SELECT QuantityChange FROM StockMovements WHERE ReferenceId = @SaleId AND MovementType = 'SaleOut';",
                new { saleResult.SaleId });
            Assert.Equal(-4, movementQty);
        }

        // Kısmi iade: 1 adet iade -> 50 * (180 / 200) = 45.00 TL (Kartlı iade!)
        var partialReturn = await saleService.ReturnItemsAsync(new SaleReturnRequest(
            saleResult.SaleId,
            [new ReturnItemRequest(detail.Items[0].SaleItemId, 1)],
            "Müşteri vazgeçti"));

        Assert.Equal(45.00m, partialReturn.RefundAmount);
        Assert.False(partialReturn.IsFullCancellation);
        Assert.Equal(2, stockChangedCount);

        // Gün sonu raporu: Kartlı iade fiziksel nakit çekmecesinden düşmemeli, toplam cirodan düşmeli
        var report = await reportService.GetDailyReportAsync(DateTime.Today);
        Assert.Equal(1, report.TotalSaleCount);
        Assert.Equal(0m, report.CashSalesTotal);
        Assert.Equal(180.00m, report.CardSalesTotal);
        Assert.Equal(45.00m, report.RefundsTotal);
        Assert.Equal(0m, report.NetCashInDrawer);
        Assert.Equal(135.00m, report.GrandTotalRevenue);

        // Boş günde SUM() dönüşümleri decimal sıfır olarak hatasız dönmeli
        var emptyDayReport = await reportService.GetDailyReportAsync(DateTime.Today.AddDays(-10));
        Assert.Equal(0, emptyDayReport.TotalSaleCount);
        Assert.Equal(0m, emptyDayReport.NetCashInDrawer);
        Assert.Equal(0m, emptyDayReport.GrandTotalRevenue);
    }

    [Fact]
    public void BarcodeScannerHelper_RespectsTextBoxGuardAndReadsFastInput()
    {
        var helper = new BarcodeScannerHelper(maxCharIntervalMs: 120, minBarcodeLength: 4);
        string? scanned = null;
        helper.BarcodeScanned += code => scanned = code;

        using var regularTextBox = new TextBox();
        foreach (var ch in "86901234")
        {
            Assert.False(helper.ProcessKeyPress(ch, regularTextBox));
        }
        Assert.False(helper.ProcessKeyPress('\r', regularTextBox));
        Assert.Null(scanned);

        using var barcodeTextBox = new TextBox { Tag = "BarcodeInput" };
        foreach (var ch in "86901234")
        {
            Assert.False(helper.ProcessKeyPress(ch, barcodeTextBox));
        }
        Assert.True(helper.ProcessKeyPress('\r', barcodeTextBox));
        Assert.Equal("86901234", scanned);
    }
}
