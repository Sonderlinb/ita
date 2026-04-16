using Scalar.AspNetCore;
using CatalogService.Repositories;
using CatalogService.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

    builder.Services.Configure<MongoDbSettings>(options =>
{
    options.ConnectionString =
        Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING")
        ?? builder.Configuration["MongoDbSettings:ConnectionString"]
        ?? string.Empty;

    options.DatabaseName =
        builder.Configuration["MongoDbSettings:DatabaseName"]
        ?? "CatalogDb";

    options.ProductsCollectionName =
        builder.Configuration["MongoDbSettings:ProductsCollectionName"]
        ?? "Products";
});

builder.Services.AddSingleton<IProductRepository, ProductRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();