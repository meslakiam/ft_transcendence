namespace Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Core.Entities;

public class StoreContext(DbContextOptions<StoreContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<ApiKeyClient> ApiClients { get; set; }
}