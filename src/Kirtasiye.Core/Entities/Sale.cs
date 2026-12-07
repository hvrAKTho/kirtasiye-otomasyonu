using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.Entities;

public class Sale
{
    public int Id { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal NetAmount { get; set; }
    public PaymentType PaymentType { get; set; }
    public int? UserId { get; set; }
    public bool IsCancelled { get; set; }
}
