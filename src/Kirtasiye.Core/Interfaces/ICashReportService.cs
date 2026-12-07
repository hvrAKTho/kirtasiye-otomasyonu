using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;

namespace Kirtasiye.Core.Interfaces;

public interface ICashReportService
{
    Task<DailyCashReport> GetDailyReportAsync(DateTime date);
    Task<IReadOnlyList<CashTransaction>> GetDailyTransactionsAsync(DateTime date);
}
