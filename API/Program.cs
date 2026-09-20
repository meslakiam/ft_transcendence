using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

if (!builder.Environment.IsDevelopment())
{
  builder.Services.AddDbContext<StoreContext>(opt =>
  {
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
  });
}
else
{
  builder.Services.AddDbContext<StoreContext>(opt =>
  {
    opt.UseSqlServer(conectionString);
  });
}

var app = builder.Build();


app.MapControllers();

app.Run();
