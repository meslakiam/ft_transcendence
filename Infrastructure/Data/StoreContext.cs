using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;


public class StoreContext(DbContextOptions options):DbContext(options)
{
  public Dbset<Product> Prouducts {get;set;}
  
}