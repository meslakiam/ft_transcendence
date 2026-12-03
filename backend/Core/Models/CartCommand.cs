namespace Core.Models;

public sealed record CartCommand(
    string OperationId,
    string Type,
    int? ProductId = null,
    int? Amount = null,
    int? Quantity = null,
    int? DeliveryMethodId = null,
    int? ExpectedRevision = null,
    string? GuestRetryKey = null);

public enum CartCommandStatus
{
    Ok,
    BadRequest,
    Conflict
}

public sealed record CartCommandResult(
    CartCommandStatus Status,
    CartView? Cart = null,
    string? ErrorCode = null,
    string? Message = null);
