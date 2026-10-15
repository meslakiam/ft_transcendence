using Core.Interfaces;
using Core.Entities;

namespace Infrastructure.Data;

public class ProductRepository : IProductRepository
{
  public Task<Product?> GetProductByIdAsync(int id)
  {
    throw new NotImplementedException();
  }

  public Task<IReadOnlyList<Product>> GetProductsAsync()
  {
    throw new NotImplementedException();
  }

  public void AddProduct(Product product)
  {
    throw new NotImplementedException();
  }

  public void UpdateProduct(Product product)
  {
    throw new NotImplementedException();
  }

  public void DeleteProduct(int id)
  {
    throw new NotImplementedException();
  }

  public bool ProductExists(int id)
  {
    throw new NotImplementedException();
  }

  public Task<bool> saveChangesAsync()
  {
    throw new NotImplementedException();
  }

}
