namespace Kirtasiye.Core.DTOs;

public record DailyCashReport(
    DateTime ReportDate,
    int TotalSaleCount,
    decimal CashSalesTotal,
    decimal CardSalesTotal,
    decimal RefundsTotal,
    decimal ExpensesTotal,
    decimal NetCashInDrawer,
    decimal GrandTotalRevenue);
