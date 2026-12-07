namespace Kirtasiye.Core.DTOs;

public record LowStockItemDto(
    int ProductId,
    string Barcode,
    string ProductName,
    string CategoryName,
    int StockQuantity,
    int MinStockLevel);
