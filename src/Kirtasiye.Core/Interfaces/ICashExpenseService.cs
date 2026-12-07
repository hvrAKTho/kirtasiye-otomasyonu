using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.Interfaces;

public interface ICashExpenseService
{
    Task AddExpenseAsync(decimal amount, string description, PaymentType paymentType = PaymentType.Cash);
    Task AddManualCashInAsync(decimal amount, string description);
}
