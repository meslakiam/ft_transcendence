using System.Text.Json.Serialization;

namespace Core.Models;

public record CartView(
    int? CartId,
    int Revision,
    int ItemCount,
    IReadOnlyList<CartLineView> Lines,
    string Currency,
    decimal Subtotal,
    int? DeliveryMethodId,
    decimal? DeliveryFee,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? Total,
    bool CanStartCheckout,
    bool CanCheckout,
    IReadOnlyList<CartIssue> Issues,
    IReadOnlyList<CartAdjustmentNotice> AdjustmentNotices);

public record CartLineView(
    int ProductId,
    string ProductName,
    string PictureUrl,
    int Quantity,
    int AvailableQuantity,
    decimal? UnitPrice,
    decimal? LineTotal,
    string Status);

public record CartIssue(
    string Code,
    int? ProductId,
    string Message);

public record CartAdjustmentNotice(
    string NoticeId,
    int ProductId,
    int PreviousQuantity,
    int NewQuantity,
    string Reason);
