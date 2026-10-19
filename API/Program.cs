using API.Authentication;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var auth = builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            ApiKeyAuthenticationHandler.SchemeName;

        options.DefaultChallengeScheme =
            ApiKeyAuthenticationHandler.SchemeName;
    });
auth.AddScheme<ApiKeyOptions, ApiKeyAuthenticationHandler>(
    ApiKeyAuthenticationHandler.SchemeName,
    options =>
    {
        options.HeaderName = "X-API-Key";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
 
