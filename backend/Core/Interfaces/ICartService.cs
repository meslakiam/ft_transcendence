using Core.Entities;
using Core.Enums;
using Core.Models;

namespace Core.Interfaces;

public interface ICartService
{
    Task<CartView> GetCartViewAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default);

    Task<CartView> BuildCartViewAsync(
        ShoppingCart? cart,
        bool isSignedIn,
        CancellationToken cancellationToken = default);

    Task<CartCommandResult> ExecuteCommandAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CartCommand command,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart?> GetCartAsync(string key);
    Task<bool> DeleteCartAsync(string key);
}
