using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.Entities;

public class CashTransaction
{
    public int Id { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.Now;
    public CashTransactionType TransactionType { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Amount { get; set; }
    public int? ReferenceSaleId { get; set; }
    public string? Description { get; set; }
}
