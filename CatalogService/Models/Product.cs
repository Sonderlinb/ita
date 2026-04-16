using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Sku { get; set; }

    public string? Brand { get; set; }

    public string? Manufacturer { get; set; }

    public string? Model { get; set; }

    public string? ImageUrl { get; set; }

    public string? ProductUrl { get; set; }

    public DateTime ReleaseDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public Offer? Offers { get; set; }
}

public class Offer
{
    public decimal Price { get; set; }

    public string Currency { get; set; } = "DKK";
}