using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tests;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BACKEND_TEST_SQL")))
            Skip = "Set BACKEND_TEST_SQL to a disposable SQL Server connection to run integration tests.";
    }
}

public class SqlCheckoutTests
{
    [SqlServerFact]
    public async Task CheckoutIsIdempotentAndExpiredOrderReleasesStock()
    {
        var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("BACKEND_TEST_SQL"))
        {
            InitialCatalog = "BackendTest_" + Guid.NewGuid().ToString("N")
        };
        var options = new DbContextOptionsBuilder<StoreContext>().UseSqlServer(connection.ConnectionString).Options;
        await using var context = new StoreContext(options);
        try
        {
            await context.Database.EnsureCreatedAsync();
            context.Users.AddRange(new AppUser { Id = "buyer", UserName = "buyer" },
                new AppUser { Id = "seller", UserName = "seller" });
            var product = new Product { Name = "Item", Description = "Description", Type = "Type",
                Brand = "Brand", Price = 12m, QuantityInStock = 5, OwnerId = "seller" };
            var delivery = new DeliveryMethod { ShortName = "Standard", DeliveryTime = "2 days",
                Description = "Delivery", Price = 3m };
            context.Products.Add(product);
            context.DeliveryMethods.Add(delivery);
            await context.SaveChangesAsync();
            var cart = new ShoppingCart { Id = "buyer", DeliveryMethodId = delivery.Id,
                Items = [new CartItem { ProductId = product.Id, ProductName = "Item", Quantity = 2,
                    Price = 1m, Brand = "Brand", Type = "Type", PictureUrl = "" }] };
            var carts = new Mock<ICartService>();
            carts.Setup(c => c.GetCartAsync("buyer")).ReturnsAsync(cart);
            carts.Setup(c => c.RemoveOrderedItemsAsync("buyer", It.IsAny<IEnumerable<(int ProductId, int Quantity)>>()))
                .ReturnsAsync(new CartResult(CartStatus.Ok));
            var cache = Mock.Of<ICacheService>();
            var events = Mock.Of<IRealtimeEventSender>();
            var notifications = Mock.Of<INotificationService>();
            var checkout = new OrderCheckoutService(context, carts.Object, new UnitOfWork(context), cache,
                events, notifications, NullLogger<OrderCheckoutService>.Instance);
            var id = Guid.NewGuid();
            var address = new OrderAddress { FullName = "Buyer", Line1 = "Street", City = "City",
                State = "State", PostalCode = "12345", Country = "Country" };

            var first = await checkout.CreateAsync("buyer", id, address);
            var retry = await checkout.CreateAsync("buyer", id, address);
            Assert.True(first.Created);
            Assert.False(retry.Created);
            Assert.Equal(first.Order!.Id, retry.Order!.Id);
            Assert.Equal(27m, first.Order.Total); // SQL price, not the price supplied in the cart.
            context.ChangeTracker.Clear();
            Assert.Equal(3, (await context.Products.SingleAsync()).QuantityInStock);
            Assert.Equal(1, await context.Orders.CountAsync());

            await context.Orders.ExecuteUpdateAsync(s => s.SetProperty(o => o.OrderDate, DateTime.UtcNow.AddDays(-2)));
            var payments = new OrderPaymentService(context, Mock.Of<IStripePaymentGateway>(), new UnitOfWork(context),
                cache, events, notifications, NullLogger<OrderPaymentService>.Instance);
            Assert.Equal(1, await payments.ExpireUnpaidAsync());
            Assert.Equal(0, await payments.ExpireUnpaidAsync());
            context.ChangeTracker.Clear();
            Assert.Equal(OrderStatus.Cancelled, (await context.Orders.SingleAsync()).Status);
            Assert.Equal(5, (await context.Products.SingleAsync()).QuantityInStock);

            // Two independent requests compete for the last units. SQL must
            // reserve stock for only one of them.
            cart.Items[0].Quantity = 4;
            await using var firstContext = new StoreContext(options);
            await using var secondContext = new StoreContext(options);
            OrderCheckoutService Service(StoreContext db) => new(db, carts.Object, new UnitOfWork(db),
                cache, events, notifications, NullLogger<OrderCheckoutService>.Instance);
            var results = await Task.WhenAll(
                Service(firstContext).CreateAsync("buyer", Guid.NewGuid(), address),
                Service(secondContext).CreateAsync("buyer", Guid.NewGuid(), address));
            Assert.Single(results, result => result.Created);
            Assert.Single(results, result => result.FailureKind == CheckoutFailure.Conflict);
            context.ChangeTracker.Clear();
            Assert.Equal(1, (await context.Products.SingleAsync()).QuantityInStock);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync();
        }
    }
}
