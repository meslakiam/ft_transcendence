using API.DTOs;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

[Authorize]
public class CartController(
    ICartService cartService,
    IGenericRepository<Product> productRepository,
    IGenericRepository<DeliveryMethod> deliveryRepository) : BaseApiController
{
    private string? GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(userId) ? null : userId;
    }

    private static string BuildCartKey(string userId) => $"cart:user:{userId}";

    // Load all cart products in one query. The specification also excludes
    // products belonging to deleted sellers.
    private async Task<Dictionary<int, Product>> LoadCartProductsAsync(
        IEnumerable<int> productIds)
    {
        var ids = productIds.Distinct().Take(50).ToList();
        if (ids.Count == 0)
            return [];

        var spec = new ProductSpecification(new ProductSpecParams
        {
            Ids = ids.Select(id => id.ToString()).ToList(),
            PageSize = 50
        });

        var products = await productRepository.ListAsync(spec);
        return products.ToDictionary(product => product.Id);
    }

    private static LegacyCartResponse ToResponse(
        string key,
        ShoppingCart? cart,
        Dictionary<int, Product> products)
    {
        var items = (cart?.Items ?? [])
            .Select(item =>
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    return new LegacyCartItemResponse(
                        ProductId: item.ProductId,
                        ProductName: string.Empty,
                        Price: 0m,
                        Quantity: item.Quantity,
                        PictureUrl: string.Empty,
                        Brand: string.Empty,
                        Type: string.Empty);
                }

                var pictureUrl = product.Images
                    .OrderBy(image => image.SortOrder)
                    .ThenBy(image => image.Id)
                    .FirstOrDefault()?.Url ?? string.Empty;

                return new LegacyCartItemResponse(
                    ProductId: item.ProductId,
                    ProductName: product.Name,
                    Price: product.Price,
                    Quantity: item.Quantity,
                    PictureUrl: pictureUrl,
                    Brand: product.Brand,
                    Type: product.Type);
            })
            .ToList();

        return new LegacyCartResponse(key, items, cart?.DeliveryMethodId);
    }

    [HttpGet]
    public async Task<ActionResult<LegacyCartResponse>> GetCart()
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var key = BuildCartKey(userId);
        var cart = await cartService.GetCartAsync(key);
        var products = cart is null
            ? []
            : await LoadCartProductsAsync(cart.Items.Select(item => item.ProductId));

        return Ok(ToResponse(key, cart, products));
    }

    [HttpPost]
    public async Task<ActionResult<LegacyCartResponse>> UpdateCart([FromBody] CartUpdateDto dto)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var key = BuildCartKey(userId);

        // [ApiController] validates Items required/max 50 and the item
        // ProductId/Quantity ranges using CartUpdateDto data annotations.
        if (dto.Items.Any(item => item is null))
            return BadRequest("Invalid cart item.");

        if (dto.Items.Select(item => item.ProductId).Distinct().Count() != dto.Items.Count)
            return BadRequest("Duplicate products are not allowed");

        var products = await LoadCartProductsAsync(dto.Items.Select(item => item.ProductId));
        var items = new List<CartItem>();

        foreach (var requested in dto.Items)
        {
            // Missing, sold-out and deleted-seller products are dropped rather
            // than rejecting the entire cart update.
            if (!products.TryGetValue(requested.ProductId, out var product) ||
                product.QuantityInStock <= 0)
                continue;

            items.Add(new CartItem
            {
                ProductId = product.Id,
                Quantity = Math.Min(requested.Quantity, product.QuantityInStock)
            });
        }

        if (dto.DeliveryMethodId is int deliveryId)
        {
            var delivery = await deliveryRepository.GetByIdAsync(deliveryId);
            if (delivery is null || delivery.Price < 0)
                return BadRequest("Invalid delivery method");
        }

        var cart = new ShoppingCart
        {
            OwnerKind = CartOwnerKind.Account,
            OwnerId = userId,
            Items = items,
            DeliveryMethodId = dto.DeliveryMethodId
        };

        var saved = await cartService.SetCartAsync(cart);
        return saved is null ? StatusCode(503) : Ok(ToResponse(key, saved, products));
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteCart()
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        await cartService.DeleteCartAsync(BuildCartKey(userId));
        return NoContent();
    }

    public sealed record LegacyCartResponse(
        string Id,
        List<LegacyCartItemResponse> Items,
        int? DeliveryMethodId);

    public sealed record LegacyCartItemResponse(
        int ProductId,
        string ProductName,
        decimal Price,
        int Quantity,
        string PictureUrl,
        string Brand,
        string Type);
}
