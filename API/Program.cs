using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = File.ReadAllText("../secrets/connection_string").Trim();

builder.Services.AddDbContext<StoreContext>(opt =>
    opt.UseSqlServer(connectionString)
);

// Add services to the container.

builder.Services.AddControllers();


var app = builder.Build();

app.MapControllers();

app.Run();

