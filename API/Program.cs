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
builder.Services.AddScoped<IProductRepository, ProductRepository>();


var app = builder.Build();

app.MapControllers();

app.Run();

