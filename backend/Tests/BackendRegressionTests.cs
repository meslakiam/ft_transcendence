using API.Services;
using Core.Entities;
using Core.Exceptions;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using StackExchange.Redis;
using Xunit;

namespace Tests;

public class BackendRegressionTests
{
    [Fact]
    public async Task MalformedCachedJsonIsTreatedAsCacheMiss()
    {
        var database = new Mock<IDatabase>();
        database.Setup(db => db.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync((RedisValue)"{invalid json");
        var redis = new Mock<IConnectionMultiplexer>();
        redis.SetupGet(connection => connection.IsConnected).Returns(true);
        redis.Setup(connection => connection.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
            .Returns(database.Object);
        var cache = new RedisCacheService(redis.Object, NullLogger<RedisCacheService>.Instance);

        Assert.Null(await cache.GetAsync<Product>("product"));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task ProductDetailsRespectSellerDeletion(bool deleted, bool visible)
    {
        var product = new Product
        {
            Id = 42, Name = "Item", Description = "Description", Brand = "Brand", Type = "Type",
            Owner = new AppUser { IsDeleted = deleted }
        };
        var repository = new Mock<IGenericRepository<Product>>();
        repository.Setup(repo => repo.GetEntityWithSpec(It.IsAny<ISpecification<Product>>()))
            .ReturnsAsync((ISpecification<Product> spec) => spec.ApplyCriteria(new[] { product }.AsQueryable()).SingleOrDefault());
        var cache = new Mock<ICacheService>();
        cache.Setup(c => c.GetAsync<long>(It.IsAny<string>())).ReturnsAsync(0);
        cache.Setup(c => c.SetAsync(It.IsAny<string>(), It.IsAny<Product>(), It.IsAny<TimeSpan>()))
            .Returns(Task.CompletedTask);
        using var context = new StoreContext(new DbContextOptionsBuilder<StoreContext>()
            .UseSqlServer("Server=localhost;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .Options);
        var service = new ProductService(repository.Object, Mock.Of<IGenericRepository<Image>>(),
            Mock.Of<IImageService>(), cache.Object, Mock.Of<INotificationService>(),
            Mock.Of<IRealtimeEventSender>(), context, NullLogger<ProductService>.Instance);

        if (visible)
            Assert.Equal(product, await service.GetProductAsync(42));
        else
            await Assert.ThrowsAsync<NotFoundException>(() => service.GetProductAsync(42));

        cache.Verify(c => c.GetAsync<Product>(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task NotificationFailureDoesNotEscapeOrChangeCallerContext()
    {
        using var context = new StoreContext(new DbContextOptionsBuilder<StoreContext>()
            .UseSqlServer("Server=localhost;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .Options);
        var scopes = new Mock<IServiceScopeFactory>();
        scopes.Setup(factory => factory.CreateScope()).Throws(new InvalidOperationException("Database unavailable"));
        var sender = new Mock<IRealtimeEventSender>();
        var service = new NotificationService(context, sender.Object, scopes.Object,
            NullLogger<NotificationService>.Instance);

        await service.CreateNotificationAsync("user", NotificationType.AccountCreated, null, null);

        Assert.Empty(context.ChangeTracker.Entries());
        sender.Verify(sender => sender.SendToUserAsync(It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void CatalogFiltersExcludeDeletedSellers()
    {
        var products = new[]
        {
            new Product { Id = 1, Name = "Active", Description = "D", Brand = "B", Type = "T", Owner = new AppUser() },
            new Product { Id = 2, Name = "Deleted", Description = "D", Brand = "B", Type = "T", Owner = new AppUser { IsDeleted = true } },
            new Product { Id = 3, Name = "Legacy", Description = "D", Brand = "B", Type = "T" }
        }.AsQueryable();

        Assert.Equal(new[] { 1, 3 }, new BrandListSpecification().ApplyCriteria(products).Select(p => p.Id));
        Assert.Equal(new[] { 1, 3 }, new TypeListSpecification().ApplyCriteria(products).Select(p => p.Id));
    }
}
