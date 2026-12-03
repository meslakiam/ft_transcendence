using System.ComponentModel.DataAnnotations;
using Core.Models;

namespace API.DTOs;

public sealed class CartCommandDto
{
    [Required]
    [MaxLength(128)]
    public string OperationId { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string Type { get; set; } = string.Empty;

    public int? ProductId { get; set; }

    public int? Amount { get; set; }

    public int? Quantity { get; set; }

    public int? DeliveryMethodId { get; set; }

    public int? ExpectedRevision { get; set; }

    [MaxLength(128)]
    public string? GuestRetryKey { get; set; }
}

public sealed record CartConflictResponse(
    string Code,
    CartView? Cart);
