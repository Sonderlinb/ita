using CatalogService.Models;

namespace CatalogService.Repositories;

public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    Product? GetById(string id);
    Product Create(Product product);
    bool Update(string id, Product product);
    bool Delete(string id);
}