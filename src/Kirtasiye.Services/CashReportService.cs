using Dapper;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Services;

public sealed class CashReportService : ICashReportService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CashReportService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<DailyCashReport> GetDailyReportAsync(DateTime date)
    {
        var startDate = date.Date;
        var endDate = startDate.AddDays(1);

        const string saleCountSql = """
            SELECT COUNT(1)
            FROM Sales
            WHERE SaleDate >= @StartDate AND SaleDate < @EndDate AND IsCancelled = 0;
            """;

        const string sumsSql = """
            SELECT
                COALESCE(SUM(CASE WHEN TransactionType = 'SaleIn' AND PaymentType = 'Cash' THEN Amount ELSE 0 END), 0) AS CashSales,
                COALESCE(SUM(CASE WHEN TransactionType = 'SaleIn' AND PaymentType = 'Card' THEN Amount ELSE 0 END), 0) AS CardSales,
                COALESCE(SUM(CASE WHEN TransactionType = 'RefundOut' AND PaymentType = 'Cash' THEN Amount ELSE 0 END), 0) AS CashRefunds,
                COALESCE(SUM(CASE WHEN TransactionType = 'RefundOut' THEN Amount ELSE 0 END), 0) AS TotalRefunds,
                COALESCE(SUM(CASE WHEN TransactionType = 'ExpenseOut' AND PaymentType = 'Cash' THEN Amount ELSE 0 END), 0) AS CashExpenses,
                COALESCE(SUM(CASE WHEN TransactionType = 'ExpenseOut' THEN Amount ELSE 0 END), 0) AS TotalExpenses,
                COALESCE(SUM(CASE WHEN TransactionType = 'ManualIn' AND PaymentType = 'Cash' THEN Amount ELSE 0 END), 0) AS CashManualIn
            FROM CashTransactions
            WHERE TransactionDate >= @StartDate AND TransactionDate < @EndDate;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var parameters = new { StartDate = startDate, EndDate = endDate };

        var totalSaleCount = await conn.ExecuteScalarAsync<int>(saleCountSql, parameters);
        var sums = await conn.QuerySingleAsync<CashSumsRow>(sumsSql, parameters);

        var netCashInDrawer = sums.CashSales + sums.CashManualIn - sums.CashExpenses - sums.CashRefunds;
        var grandTotalRevenue = sums.CashSales + sums.CardSales - sums.TotalRefunds;

        return new DailyCashReport(
            startDate,
            totalSaleCount,
            sums.CashSales,
            sums.CardSales,
            sums.TotalRefunds,
            sums.TotalExpenses,
            netCashInDrawer,
            grandTotalRevenue);
    }

    public async Task<IReadOnlyList<CashTransaction>> GetDailyTransactionsAsync(DateTime date)
    {
        var startDate = date.Date;
        var endDate = startDate.AddDays(1);

        const string sql = """
            SELECT Id, TransactionDate, TransactionType, PaymentType, Amount, ReferenceSaleId, Description
            FROM CashTransactions
            WHERE TransactionDate >= @StartDate AND TransactionDate < @EndDate
            ORDER BY TransactionDate DESC, Id DESC;
            """;

        using var conn = _connectionFactory.CreateOpenConnection();
        var rows = await conn.QueryAsync<CashTransaction>(sql, new { StartDate = startDate, EndDate = endDate });
        return rows.ToList();
    }

    private sealed class CashSumsRow
    {
        public decimal CashSales { get; set; }
        public decimal CardSales { get; set; }
        public decimal CashRefunds { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal CashExpenses { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal CashManualIn { get; set; }
    }
}
