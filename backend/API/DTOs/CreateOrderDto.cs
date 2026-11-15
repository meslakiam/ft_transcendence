using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateOrderDto
{
    // Reuse the same UUID when retrying the same checkout request.
    [Required]
    public Guid CheckoutId { get; set; }

    [Required]
    public ShippingAddressDto? ShippingAddress { get; set; }
}

// A recipient's name is independent of the account's FirstName/LastName.
// Keep this checkout contract self-contained until the shared Address DTO merges.
public class ShippingAddressDto
{
    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Line1 { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Line2 { get; set; }

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;
}
