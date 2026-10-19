using API.Middelware;
using Infrastructure.Data;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connectionString = File.ReadAllText("../secrets/connection_string").Trim();

builder.Services.AddDbContext<StoreContext>(opt =>
    opt.UseSqlServer(connectionString)
);

// Add services to the container.

builder.Services.AddControllers();

// builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

builder.Services.AddCors();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddelware>();

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200", "https://localhost:4200"));

app.MapControllers();

try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<StoreContext>();
    await context.Database.MigrateAsync();
    await StoreContextSeed.SeedAsync(context);
}
catch (Exception ex)
{
    Console.WriteLine($"Error during migration: {ex.Message}");
}

app.Run();

