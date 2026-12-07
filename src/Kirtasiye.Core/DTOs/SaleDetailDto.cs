using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.DTOs;

public record SaleItemDetailDto(
    int SaleItemId,
    int ProductId,
    string Barcode,
    string ProductName,
    int Quantity,
    int ReturnedQuantity,
    decimal UnitPrice,
    decimal LineTotal)
{
    public int RemainingQuantity => Quantity - ReturnedQuantity;
}

public record SaleDetailDto(
    int SaleId,
    string ReceiptNo,
    DateTime SaleDate,
    decimal TotalAmount,
    decimal DiscountAmount,
    decimal NetAmount,
    PaymentType PaymentType,
    bool IsCancelled,
    IReadOnlyList<SaleItemDetailDto> Items);
