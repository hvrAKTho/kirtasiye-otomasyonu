namespace Kirtasiye.Core.Exceptions;

public class InsufficientStockException : BusinessException
{
    public string ProductName { get; }
    public int AvailableStock { get; }
    public int RequestedQuantity { get; }

    public InsufficientStockException(string productName, int availableStock, int requestedQuantity)
        : base($"'{productName}' ürünü için yetersiz stok. Mevcut stok: {availableStock}, istenen miktar: {requestedQuantity}.")
    {
        ProductName = productName;
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }
}
