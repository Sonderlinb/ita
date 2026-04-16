namespace CatalogService.Configuration;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "CatalogDb";
    public string ProductsCollectionName { get; set; } = "Products";
}