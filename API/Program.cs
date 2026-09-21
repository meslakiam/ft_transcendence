using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

builder.Services.AddControllers();


builder.Services.AddDbContext<StoreContext>(opt =>
{
  opt.UseSqlServer(connectionString);
});


var app = builder.Build();


app.MapControllers();

app.Run();
