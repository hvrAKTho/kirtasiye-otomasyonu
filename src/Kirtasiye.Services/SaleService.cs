using Dapper;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Services;

public sealed class SaleService : ISaleService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IStockAlertService _stockAlertService;

    public SaleService(IDbConnectionFactory connectionFactory, IStockAlertService stockAlertService)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _stockAlertService = stockAlertService ?? throw new ArgumentNullException(nameof(stockAlertService));
    }

    public async Task<SaleResult> CompleteSaleAsync(SaleRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new BusinessException("Satış sepeti boş olamaz.");
        }

        if (request.DiscountAmount < 0m)
        {
            throw new BusinessException("İndirim tutarı negatif olamaz.");
        }

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                throw new BusinessException("Sepetteki her ürünün miktarı 0'dan büyük olmalıdır.");
            }
        }

        var mergedItems = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new SaleCartItem(g.Key, g.Sum(x => x.Quantity)))
            .ToList();

        var now = DateTime.Now;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        const string getProductSql = """
            SELECT Id, Barcode, Name, CategoryId, PurchasePrice, SalePrice, StockQuantity, MinStockLevel, IsActive, CreatedAt
            FROM Products
            WHERE Id = @Id AND IsActive = 1;
            """;

        var lineEntries = new List<(Product Product, int Quantity, decimal LineTotal)>(mergedItems.Count);
        decimal grossTotal = 0m;

        foreach (var item in mergedItems)
        {
            var product = await conn.QuerySingleOrDefaultAsync<Product>(getProductSql, new { Id = item.ProductId }, tx);
            if (product is null)
            {
                throw new BusinessException($"Ürün bulunamadı veya pasif durumda (Id: {item.ProductId}).");
            }

            if (product.StockQuantity < item.Quantity)
            {
                throw new InsufficientStockException(product.Name, product.StockQuantity, item.Quantity);
            }

            var lineTotal = Math.Round(product.SalePrice * item.Quantity, 2, MidpointRounding.AwayFromZero);
            grossTotal += lineTotal;
            lineEntries.Add((product, item.Quantity, lineTotal));
        }

        var netAmount = grossTotal - request.DiscountAmount;
        if (netAmount < 0m)
        {
            throw new BusinessException("İndirim tutarı toplam satış tutarından büyük olamaz.");
        }

        decimal changeAmount = 0m;
        if (request.PaymentType == PaymentType.Cash)
        {
            if (request.ReceivedAmount < netAmount)
            {
                throw new BusinessException("Alınan nakit tutar net satış tutarından az olamaz.");
            }

            changeAmount = request.ReceivedAmount - netAmount;
        }

        var receiptNo = await GenerateUniqueReceiptNoAsync(conn, tx, now);

        const string insertSaleSql = """
            INSERT INTO Sales (ReceiptNo, SaleDate, TotalAmount, DiscountAmount, NetAmount, PaymentType, UserId, IsCancelled)
            VALUES (@ReceiptNo, @SaleDate, @TotalAmount, @DiscountAmount, @NetAmount, @PaymentType, @UserId, 0);
            SELECT last_insert_rowid();
            """;

        var saleId = await conn.ExecuteScalarAsync<int>(insertSaleSql, new
        {
            ReceiptNo = receiptNo,
            SaleDate = now,
            TotalAmount = grossTotal,
            DiscountAmount = request.DiscountAmount,
            NetAmount = netAmount,
            PaymentType = request.PaymentType.ToString(),
            UserId = request.UserId
        }, tx);

        const string insertSaleItemSql = """
            INSERT INTO SaleItems (SaleId, ProductId, Quantity, ReturnedQuantity, UnitPrice, LineTotal)
            VALUES (@SaleId, @ProductId, @Quantity, 0, @UnitPrice, @LineTotal);
            """;

        const string deductStockSql = """
            UPDATE Products
            SET StockQuantity = StockQuantity - @Qty
            WHERE Id = @ProductId AND IsActive = 1 AND StockQuantity >= @Qty;
            """;

        const string insertMovementSql = """
            INSERT INTO StockMovements (ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt)
            VALUES (@ProductId, @MovementType, @QuantityChange, @ReferenceId, @Note, @CreatedAt);
            """;

        foreach (var line in lineEntries)
        {
            await conn.ExecuteAsync(insertSaleItemSql, new
            {
                SaleId = saleId,
                ProductId = line.Product.Id,
                Quantity = line.Quantity,
                UnitPrice = line.Product.SalePrice,
                LineTotal = line.LineTotal
            }, tx);

            var affected = await conn.ExecuteAsync(deductStockSql, new
            {
                ProductId = line.Product.Id,
                Qty = line.Quantity
            }, tx);

            if (affected == 0)
            {
                throw new InsufficientStockException(line.Product.Name, line.Product.StockQuantity, line.Quantity);
            }

            await conn.ExecuteAsync(insertMovementSql, new
            {
                ProductId = line.Product.Id,
                MovementType = StockMovementType.SaleOut.ToString(),
                QuantityChange = -line.Quantity,
                ReferenceId = saleId,
                Note = $"Satış Fişi: {receiptNo}",
                CreatedAt = now
            }, tx);
        }

        const string insertCashTxSql = """
            INSERT INTO CashTransactions (TransactionDate, TransactionType, PaymentType, Amount, ReferenceSaleId, Description)
            VALUES (@TransactionDate, @TransactionType, @PaymentType, @Amount, @ReferenceSaleId, @Description);
            """;

        await conn.ExecuteAsync(insertCashTxSql, new
        {
            TransactionDate = now,
            TransactionType = CashTransactionType.SaleIn.ToString(),
            PaymentType = request.PaymentType.ToString(),
            Amount = netAmount,
            ReferenceSaleId = saleId,
            Description = $"Satış Fişi: {receiptNo}"
        }, tx);

        tx.Commit();
        _stockAlertService.NotifyStockChanged();

        return new SaleResult(saleId, receiptNo, netAmount, changeAmount);
    }

    public async Task<SaleReturnResult> ReturnItemsAsync(SaleReturnRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new BusinessException("İade edilecek en az bir kalem seçilmelidir.");
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new BusinessException("İade nedeni boş bırakılamaz.");
        }

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                throw new BusinessException("İade miktarı 0'dan büyük olmalıdır.");
            }
        }

        var mergedReturns = request.Items
            .GroupBy(i => i.SaleItemId)
            .Select(g => new ReturnItemRequest(g.Key, g.Sum(x => x.Quantity)))
            .ToList();

        var now = DateTime.Now;

        using var conn = _connectionFactory.CreateOpenConnection();
        using var tx = conn.BeginTransaction();

        const string getSaleSql = """
            SELECT Id, ReceiptNo, SaleDate, TotalAmount, DiscountAmount, NetAmount, PaymentType, UserId, IsCancelled
            FROM Sales
            WHERE Id = @SaleId;
            """;

        var sale = await conn.QuerySingleOrDefaultAsync<Sale>(getSaleSql, new { SaleId = request.SaleId }, tx);
        if (sale is null)
        {
            throw new BusinessException($"Satış kaydı bulunamadı (Id: {request.SaleId}).");
        }

        if (sale.IsCancelled)
        {
            throw new BusinessException($"'{sale.ReceiptNo}' numaralı fiş zaten tamamen iptal/iade edilmiştir.");
        }

        const string getSaleItemsSql = """
            SELECT Id, SaleId, ProductId, Quantity, ReturnedQuantity, UnitPrice, LineTotal
            FROM SaleItems
            WHERE SaleId = @SaleId;
            """;

        var saleItems = (await conn.QueryAsync<SaleItem>(getSaleItemsSql, new { SaleId = sale.Id }, tx))
            .ToDictionary(x => x.Id);

        var netRatio = sale.TotalAmount > 0m ? sale.NetAmount / sale.TotalAmount : 1m;
        decimal totalRefundAmount = 0m;

        const string updateSaleItemSql = """
            UPDATE SaleItems
            SET ReturnedQuantity = ReturnedQuantity + @ReturnQty
            WHERE Id = @SaleItemId;
            """;

        const string restoreStockSql = """
            UPDATE Products
            SET StockQuantity = StockQuantity + @ReturnQty
            WHERE Id = @ProductId;
            """;

        const string insertMovementSql = """
            INSERT INTO StockMovements (ProductId, MovementType, QuantityChange, ReferenceId, Note, CreatedAt)
            VALUES (@ProductId, @MovementType, @QuantityChange, @ReferenceId, @Note, @CreatedAt);
            """;

        foreach (var reqItem in mergedReturns)
        {
            if (!saleItems.TryGetValue(reqItem.SaleItemId, out var dbItem))
            {
                throw new BusinessException($"Satış kalemi fişe ait değil veya bulunamadı (SaleItemId: {reqItem.SaleItemId}).");
            }

            var remainingQty = dbItem.Quantity - dbItem.ReturnedQuantity;
            if (reqItem.Quantity > remainingQty)
            {
                throw new BusinessException(
                    $"İade miktarı kalan miktarı aşamaz. Kalan miktar: {remainingQty}, istenen: {reqItem.Quantity}.");
            }

            var itemRefund = Math.Round(dbItem.UnitPrice * reqItem.Quantity * netRatio, 2, MidpointRounding.AwayFromZero);
            totalRefundAmount += itemRefund;

            await conn.ExecuteAsync(updateSaleItemSql, new
            {
                ReturnQty = reqItem.Quantity,
                SaleItemId = dbItem.Id
            }, tx);

            await conn.ExecuteAsync(restoreStockSql, new
            {
                ReturnQty = reqItem.Quantity,
                ProductId = dbItem.ProductId
            }, tx);

            await conn.ExecuteAsync(insertMovementSql, new
            {
                ProductId = dbItem.ProductId,
                MovementType = StockMovementType.ReturnIn.ToString(),
                QuantityChange = reqItem.Quantity,
                ReferenceId = sale.Id,
                Note = $"İade ({sale.ReceiptNo}): {request.Reason.Trim()}",
                CreatedAt = now
            }, tx);
        }

        const string remainingCountSql = """
            SELECT COUNT(1)
            FROM SaleItems
            WHERE SaleId = @SaleId AND ReturnedQuantity < Quantity;
            """;

        var remainingLines = await conn.ExecuteScalarAsync<int>(remainingCountSql, new { SaleId = sale.Id }, tx);
        var isFullCancellation = remainingLines == 0;

        if (isFullCancellation)
        {
            const string cancelSaleSql = """
                UPDATE Sales
                SET IsCancelled = 1
                WHERE Id = @SaleId;
                """;

            await conn.ExecuteAsync(cancelSaleSql, new { SaleId = sale.Id }, tx);
        }

        const string insertRefundCashSql = """
            INSERT INTO CashTransactions (TransactionDate, TransactionType, PaymentType, Amount, ReferenceSaleId, Description)
            VALUES (@TransactionDate, @TransactionType, @PaymentType, @Amount, @ReferenceSaleId, @Description);
            """;

        await conn.ExecuteAsync(insertRefundCashSql, new
        {
            TransactionDate = now,
            TransactionType = CashTransactionType.RefundOut.ToString(),
            PaymentType = sale.PaymentType.ToString(),
            Amount = totalRefundAmount,
            ReferenceSaleId = sale.Id,
            Description = $"İade ({sale.ReceiptNo}): {request.Reason.Trim()}"
        }, tx);

        tx.Commit();
        _stockAlertService.NotifyStockChanged();

        return new SaleReturnResult(sale.Id, sale.ReceiptNo, totalRefundAmount, isFullCancellation);
    }

    public async Task<SaleDetailDto?> GetSaleByReceiptNoAsync(string receiptNo)
    {
        if (string.IsNullOrWhiteSpace(receiptNo))
        {
            return null;
        }

        using var conn = _connectionFactory.CreateOpenConnection();

        const string saleSql = """
            SELECT Id, ReceiptNo, SaleDate, TotalAmount, DiscountAmount, NetAmount, PaymentType, UserId, IsCancelled
            FROM Sales
            WHERE ReceiptNo = @ReceiptNo;
            """;

        var sale = await conn.QuerySingleOrDefaultAsync<Sale>(saleSql, new { ReceiptNo = receiptNo.Trim() });
        if (sale is null)
        {
            return null;
        }

        const string itemsSql = """
            SELECT
                si.Id AS SaleItemId,
                si.ProductId,
                p.Barcode,
                p.Name AS ProductName,
                si.Quantity,
                si.ReturnedQuantity,
                si.UnitPrice,
                si.LineTotal
            FROM SaleItems si
            INNER JOIN Products p ON p.Id = si.ProductId
            WHERE si.SaleId = @SaleId
            ORDER BY si.Id ASC;
            """;

        var itemRows = await conn.QueryAsync<SaleItemRow>(itemsSql, new { SaleId = sale.Id });
        var items = itemRows
            .Select(r => new SaleItemDetailDto(
                r.SaleItemId,
                r.ProductId,
                r.Barcode,
                r.ProductName,
                r.Quantity,
                r.ReturnedQuantity,
                r.UnitPrice,
                r.LineTotal))
            .ToList();

        return new SaleDetailDto(
            sale.Id,
            sale.ReceiptNo,
            sale.SaleDate,
            sale.TotalAmount,
            sale.DiscountAmount,
            sale.NetAmount,
            sale.PaymentType,
            sale.IsCancelled,
            items);
    }

    private static async Task<string> GenerateUniqueReceiptNoAsync(
        System.Data.IDbConnection conn,
        System.Data.IDbTransaction tx,
        DateTime now)
    {
        const string existsSql = "SELECT COUNT(1) FROM Sales WHERE ReceiptNo = @ReceiptNo;";

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var candidate = $"FIS-{now:yyyyMMdd-HHmmss}-{Random.Shared.Next(100, 999)}";
            var count = await conn.ExecuteScalarAsync<int>(existsSql, new { ReceiptNo = candidate }, tx);
            if (count == 0)
            {
                return candidate;
            }
        }

        return $"FIS-{now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
    }

    private sealed class SaleItemRow
    {
        public int SaleItemId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ReturnedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
