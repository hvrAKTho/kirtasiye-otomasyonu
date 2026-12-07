namespace Kirtasiye.Core.DTOs;

public record ReturnItemRequest(int SaleItemId, int Quantity);

public record SaleReturnRequest(int SaleId, IReadOnlyList<ReturnItemRequest> Items, string Reason);

public record SaleReturnResult(int SaleId, string ReceiptNo, decimal RefundAmount, bool IsFullCancellation);
