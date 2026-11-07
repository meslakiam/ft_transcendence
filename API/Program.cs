using API.Middelware;
using Infrastructure.Data;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Infrastructure.Services;
using StackExchange.Redis;
using Core.Entities;


var builder = WebApplication.CreateBuilder(args);

var connectionString = File.ReadAllText("../secrets/connection_string").Trim();

var isRunningInContainer = string.Equals(
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
    "true",
    StringComparison.OrdinalIgnoreCase);

if (!isRunningInContainer)
{
    var sqlBuilder = new SqlConnectionStringBuilder(connectionString);

    if (sqlBuilder.DataSource.StartsWith("mssql", StringComparison.OrdinalIgnoreCase))
    {
        sqlBuilder.DataSource = "localhost,1433";
        connectionString = sqlBuilder.ConnectionString;
    }
}

builder.Services.AddDbContext<StoreContext>(opt =>
    opt.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null))
);

var redisConnection =
    builder.Configuration["REDIS_CONNECTION"] ?? "localhost:6379";

builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(redisConnection));

builder.Services.AddSingleton<ICartService, CartService>();
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddEntityFrameworkStores<StoreContext>();

builder.Services.AddScoped<IPaymentService, PaymentService>();

// Add services to the container.

builder.Services.AddControllers();

// builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

builder.Services.AddCors();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddelware>();

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().AllowCredentials()
    .WithOrigins("http://localhost:4200", "https://localhost:4200"));

app.MapControllers();

app.MapGroup("api").MapIdentityApi<AppUser>();

try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<StoreContext>();
    await context.Database.MigrateAsync();
    await StoreContextSeed.SeedAsync(context);
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex,
        "Database migration or seeding failed.");

    throw;
}

app.Run();

