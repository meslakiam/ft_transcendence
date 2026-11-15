using API.DTOs;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public class OrdersController(
    IOrderService orders,
    UserManager<AppUser> users) : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(
        [FromBody] CreateOrderDto request,
        CancellationToken cancellationToken)
    {
        var userId = users.GetUserId(User);
        if (userId is null)
            return Unauthorized();

        if (request.CheckoutId == Guid.Empty)
            return BadRequest("CheckoutId must be a non-empty UUID.");

        var address = request.ShippingAddress;
        if (address is null || string.IsNullOrWhiteSpace(address.FullName) ||
            string.IsNullOrWhiteSpace(address.Line1) ||
            string.IsNullOrWhiteSpace(address.City) ||
            string.IsNullOrWhiteSpace(address.State) ||
            string.IsNullOrWhiteSpace(address.PostalCode) ||
            string.IsNullOrWhiteSpace(address.Country))
            return BadRequest("A complete shipping address is required.");

        // Match the persisted OrderAddress column sizes before hitting SQL Server.
        if (address.FullName.Trim().Length > 200 ||
            address.Line1.Trim().Length > 200 ||
            address.Line2?.Trim().Length > 200 ||
            address.City.Trim().Length > 100 ||
            address.State.Trim().Length > 100 ||
            address.PostalCode.Trim().Length > 30 ||
            address.Country.Trim().Length > 100)
            return BadRequest("Shipping address fields exceed their maximum lengths.");

        var snapshot = new OrderAddress
        {
            FullName = address.FullName.Trim(),
            Line1 = address.Line1.Trim(),
            Line2 = address.Line2?.Trim(),
            City = address.City.Trim(),
            State = address.State.Trim(),
            PostalCode = address.PostalCode.Trim(),
            Country = address.Country.Trim()
        };

        var result = await orders.CreateAsync(
            userId, request.CheckoutId, snapshot, cancellationToken);

        return result.Failure switch
        {
            CreateOrderFailure.EmptyCart => BadRequest("Cart is empty."),
            CreateOrderFailure.InvalidCart => BadRequest("Cart items are invalid."),
            CreateOrderFailure.ProductUnavailable =>
                Conflict("One or more products are unavailable, out of stock, or lack an assigned seller."),
            CreateOrderFailure.InvalidDeliveryMethod =>
                BadRequest("Choose a valid delivery method."),
            _ when result.Order is null => Problem("Order could not be created."),
            _ when !result.Created => Ok(OrderDto.FromEntity(result.Order!)),
            _ => CreatedAtAction(nameof(GetById),
                new { id = result.Order!.Id },
                OrderDto.FromEntity(result.Order!))
        };
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = users.GetUserId(User);
        if (userId is null)
            return Unauthorized();

        var order = await orders.GetByIdAsync(userId, id, cancellationToken);
        return order is null ? NotFound() : Ok(OrderDto.FromEntity(order));
    }

    [HttpGet]
    public async Task<ActionResult<OrderListDto>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = users.GetUserId(User);
        if (userId is null)
            return Unauthorized();

        if (page < 1 || page > 100_000 || pageSize < 1 || pageSize > 100)
            return BadRequest("Page must be 1-100000 and pageSize must be 1-100.");

        var result = await orders.GetForBuyerAsync(
            userId, page, pageSize, cancellationToken);

        return Ok(new OrderListDto(
            page, pageSize, result.TotalCount,
            result.Orders.Select(OrderDto.FromEntity).ToList()));
    }
}
