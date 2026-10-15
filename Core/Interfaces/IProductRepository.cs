using Core.Entities;
namespace Core.Interfaces;
public interface  IProductRepository
{
    Task<Product?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<Product>> GetProductsAsync();
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
    bool ProductExists(int id);

    Task<bool> saveChangesAsync();

}
