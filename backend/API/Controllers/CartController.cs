using System.Security.Claims;
using API.DTOs;
using Core.Enums;
using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public class CartController(ICartService cartService) : BaseApiController
{
    private string? GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(userId) ? null : userId;
    }

    [HttpGet]
    public async Task<ActionResult<CartView>> GetCart(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var cartView = await cartService.GetCartViewAsync(
            CartOwnerKind.Account,
            userId,
            cancellationToken);

        return Ok(cartView);
    }

    [HttpPost("commands")]
    public async Task<ActionResult<CartView>> ExecuteCommand(
        [FromBody] CartCommandDto dto,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var command = new CartCommand(
            OperationId: dto.OperationId ?? string.Empty,
            Type: dto.Type ?? string.Empty,
            ProductId: dto.ProductId,
            Amount: dto.Amount,
            Quantity: dto.Quantity,
            DeliveryMethodId: dto.DeliveryMethodId,
            ExpectedRevision: dto.ExpectedRevision,
            GuestRetryKey: dto.GuestRetryKey);

        var result = await cartService.ExecuteCommandAsync(
            CartOwnerKind.Account,
            userId,
            command,
            cancellationToken);

        return result.Status switch
        {
            CartCommandStatus.Ok => Ok(result.Cart),
            CartCommandStatus.BadRequest => BadRequest(result.Message ?? "Invalid cart command."),
            CartCommandStatus.Conflict => Conflict(new CartConflictResponse(
                result.ErrorCode ?? "conflict",
                result.Cart)),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
