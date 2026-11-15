using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

// Checkout is deliberately NOT payment confirmation or inventory reservation.
// Stripe webhook handling must perform those operations later.
public class OrderService(
    StoreContext context,
    ICartService carts,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<CreateOrderResult> CreateAsync(
        string buyerId,
        Guid checkoutId,
        OrderAddress shippingAddress,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindOrderAsync(buyerId, checkoutId, cancellationToken);
        if (existing is not null)
            return new CreateOrderResult(existing);

        var cartKey = $"cart:user:{buyerId}";
        var cart = await carts.GetCartAsync(cartKey);

        if (cart is null || cart.Items.Count == 0)
            return new CreateOrderResult(null, CreateOrderFailure.EmptyCart);

        if (cart.Items.Count > 50 ||
            cart.Items.Any(x => x.Quantity < 1 || x.Quantity > 99) ||
            cart.Items.Select(x => x.ProductId).Distinct().Count() != cart.Items.Count)
            return new CreateOrderResult(null, CreateOrderFailure.InvalidCart);

        if (cart.DeliveryMethodId is not int methodId)
            return new CreateOrderResult(null, CreateOrderFailure.InvalidDeliveryMethod);

        var delivery = await context.DeliveryMethods
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == methodId, cancellationToken);

        if (delivery is null || delivery.Price < 0)
            return new CreateOrderResult(null, CreateOrderFailure.InvalidDeliveryMethod);

        var items = new List<OrderItem>();
        decimal subtotal = 0m;

        foreach (var cartItem in cart.Items)
        {
            var product = await context.Products
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == cartItem.ProductId, cancellationToken);

            if (product is null ||
                product.QuantityInStock < cartItem.Quantity ||
                product.Price < 0 ||
                string.IsNullOrWhiteSpace(product.OwnerId))
                return new CreateOrderResult(null, CreateOrderFailure.ProductUnavailable);

            // Never trust product prices, names or seller IDs stored in Redis.
            items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                PictureUrl = product.PictureUrl,
                SellerId = product.OwnerId,
                UnitPrice = product.Price,
                Quantity = cartItem.Quantity
            });

            subtotal = checked(subtotal + product.Price * cartItem.Quantity);
        }

        var order = new Order
        {
            BuyerId = buyerId,
            CheckoutId = checkoutId,
            ShippingAddress = shippingAddress,
            DeliveryMethodId = delivery.Id,
            DeliveryMethodName = delivery.ShortName,
            DeliveryPrice = delivery.Price,
            Subtotal = subtotal,
            Items = items
        };

        context.Orders.Add(order);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsDuplicateCheckout(ex))
        {
            // A concurrent request using the same idempotency key already inserted it.
            context.ChangeTracker.Clear();
            var winner = await FindOrderAsync(buyerId, checkoutId, cancellationToken);
            if (winner is not null)
                return new CreateOrderResult(winner);
            throw;
        }

        // After committing, clear the cart. A Redis failure must not undo a saved order.
        try
        {
            await carts.DeleteCartAsync(cartKey);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Order {OrderId} saved, but cart cleanup failed", order.Id);
        }

        return new CreateOrderResult(order, Created: true);
    }

    public Task<Order?> GetByIdAsync(
        string buyerId,
        int orderId,
        CancellationToken cancellationToken = default) =>
        context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == orderId && x.BuyerId == buyerId,
                cancellationToken);

    public async Task<OrderPage> GetForBuyerAsync(
        string buyerId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Orders.AsNoTracking()
            .Where(x => x.BuyerId == buyerId);

        var count = await query.CountAsync(cancellationToken);
        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Items)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new OrderPage(orders, count);
    }

    private Task<Order?> FindOrderAsync(
        string buyerId,
        Guid checkoutId,
        CancellationToken cancellationToken) =>
        context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .SingleOrDefaultAsync(
                x => x.BuyerId == buyerId && x.CheckoutId == checkoutId,
                cancellationToken);

    private static bool IsDuplicateCheckout(DbUpdateException exception) =>
        exception.InnerException is SqlException sql &&
        (sql.Number == 2601 || sql.Number == 2627);
}
