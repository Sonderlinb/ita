using CatalogService.Models;
using CatalogService.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CatalogService.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _productsCollection;

    public ProductRepository(IOptions<MongoDbSettings> mongoDbSettings)
    {
        var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

        _productsCollection = mongoDatabase.GetCollection<Product>(
            mongoDbSettings.Value.ProductsCollectionName);
    }

    public IEnumerable<Product> GetAll()
    {
        return _productsCollection.Find(_ => true).ToList();
    }

    public Product? GetById(string id)
    {
        return _productsCollection.Find(p => p.Id == id).FirstOrDefault();
    }

    public Product Create(Product product)
    {
        _productsCollection.InsertOne(product);
        return product;
    }

    public bool Update(string id, Product product)
    {
        product.Id = id;

        var result = _productsCollection.ReplaceOne(p => p.Id == id, product);

        return result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _productsCollection.DeleteOne(p => p.Id == id);

        return result.DeletedCount > 0;
    }
}