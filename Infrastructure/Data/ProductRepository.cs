using Core.Interfaces;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ProductRepository(StoreContext context) : IProductRepository
{
  private readonly StoreContext _context = context;

  public async Task<Product?> GetProductByIdAsync(int id)
  {
    return await _context.Products.FindAsync(id);
  }

  public async Task<IReadOnlyList<Product>> GetProductsAsync()
  {
    return await _context.Products.ToListAsync();
  }

  public void AddProduct(Product product)
  {
    _context.Products.Add(product);
  }

  public void UpdateProduct(Product product)
  {
    _context.Entry(product).State = EntityState.Modified;
  }

  public void DeleteProduct(Product product)
  {
    _context.Products.Remove(product);
  }

  public bool ProductExists(int id)
  {
    return _context.Products.Any(p => p.Id == id);
  }

  public async Task<bool> SaveChangesAsync()
  {
    return await _context.SaveChanges() > 0);
  }

}
