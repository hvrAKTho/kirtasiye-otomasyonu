using Kirtasiye.Core.DTOs;

namespace Kirtasiye.Core.Interfaces;

public interface ISaleService
{
    Task<SaleResult> CompleteSaleAsync(SaleRequest request);
    Task<SaleReturnResult> ReturnItemsAsync(SaleReturnRequest request);
    Task<SaleDetailDto?> GetSaleByReceiptNoAsync(string receiptNo);
}
