using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateOrderDto
{
    // Send the same UUID when retrying the same checkout request.
    [Required]
    public Guid CheckoutId { get; set; }

    [Required]
    public AddressDto? ShippingAddress { get; set; }
}
