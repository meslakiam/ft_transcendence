using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

if (!LoadSecret.GetSecretFromFileEnvName("CONNECTION_STRING_FILE", out string connectionString))
{
    Console.Error.WriteLine("CONNECTION_STRING_FILE is not configure.");
    if (!LoadSecret.GetSecretFromFilePath("../secrets/connection_string", out connectionString))
        Environment.Exit(1);
}

builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(connectionString);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();


