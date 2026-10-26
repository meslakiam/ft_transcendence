using Infrastructure.Data;
using Core.Interfaces;
using API.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Infrastructure.Configuration;
using Infrastructure.Services;
using Core.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var databaseConnection = builder.Configuration.GetConnectionString("Default")
    ?? DatabaseConnection.FromSecretFile(
        builder.Configuration["DB_SERVER"],
        builder.Configuration["DB_NAME"],
        builder.Configuration["DB_USER"],
        builder.Configuration["DB_SA_PASSWORD_FILE"]);
var redisConnection = builder.Configuration["REDIS_CONNECTION"] ?? "redis:6379";

builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(databaseConnection, sql =>
    {
        sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
        sql.CommandTimeout(30);
    }));


builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddEntityFrameworkStores<StoreContext>();


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddCors();

var redisOptions = ConfigurationOptions.Parse(redisConnection);
redisOptions.AbortOnConnectFail = false;
redisOptions.ConnectRetry = 3;
redisOptions.ConnectTimeout = 5000;
redisOptions.SyncTimeout = 5000;
redisOptions.AsyncTimeout = 5000;
redisOptions.ClientName = "marketplace-api";

builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(redisOptions));

builder.Services.AddSingleton<ICartService, CartService>();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<StoreContext>("sqlserver", tags: new[] { "ready" })
    .AddCheck<RedisHealthCheck>("redis", tags: new[] { "ready" });
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(options => options.AllowAnyHeader().AllowAnyMethod()
    .WithOrigins("http://localhost:4200", "https://localhost:4200"));

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});
app.MapHealthChecks("/health/ready");

// Keep the existing public endpoint as a readiness alias for Compose/nginx.

app.MapHealthChecks("/health");
app.MapControllers();
app.MapGroup("/api").MapIdentityApi<AppUser>();
try
{
    using var scope = app.Services.CreateScope();
    var store = scope.ServiceProvider.GetRequiredService<StoreContext>();
    await StoreContextSeed.SeedAsync(store);
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Product database initialization failed");
    throw;
}
app.Run();
