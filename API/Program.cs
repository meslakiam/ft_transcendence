using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// TODO : this to be checked before being inmplemented in the real deal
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
