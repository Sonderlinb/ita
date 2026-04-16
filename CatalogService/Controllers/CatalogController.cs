﻿using Microsoft.AspNetCore.Mvc;
using CatalogService.Models;
using CatalogService.Repositories;

namespace CatalogService.Controllers;

[ApiController]
[Route("products")]
public class CatalogController : ControllerBase
{
    private readonly ILogger<CatalogController> _logger;
    private readonly IProductRepository _productRepository;

    public CatalogController(ILogger<CatalogController> logger, IProductRepository productRepository)
    {
        _logger = logger;
        _productRepository = productRepository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        var products = _productRepository.GetAll();
        return Ok(products);
    }

    [HttpGet("{productId}")]
    public ActionResult<Product> GetById(string productId)
    {
        var product = _productRepository.GetById(productId);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        var createdProduct = _productRepository.Create(product);

        return CreatedAtAction(nameof(GetById), new { productId = createdProduct.Id }, createdProduct);
    }

    [HttpPut("{productId}")]
    public ActionResult Update(string productId, Product product)
    {
        var updated = _productRepository.Update(productId, product);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{productId}")]
    public ActionResult Delete(string productId)
    {
        var deleted = _productRepository.Delete(productId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}