using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.DTOs;

public record SaleRequest(
    IReadOnlyList<SaleCartItem> Items,
    PaymentType PaymentType,
    decimal DiscountAmount,
    decimal ReceivedAmount,
    int? UserId = null);
