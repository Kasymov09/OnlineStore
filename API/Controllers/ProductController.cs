using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController
{
    private readonly IProductService  productService = new ProductService();

    [HttpGet]
    public Task<Response<List<Product>>> GetProducts()
    {
        return productService.GetProductsAsync();
    }

    [HttpGet("{id:int}")]
    public Task<Response<Product?>> GetProduct(int id)
    {
        return productService.GetProductByIdAsync(id);
    }

    [HttpPost]
    public Task<Response<string>> CreateProduct(Product product)
    {
        return productService.AddProductAsync(product);
    }

    [HttpPut("{id:int}")]
    public Task<Response<string>> UpdateProduct(Product product)
    {
         return productService.UpdateProductAsync(product);
    }

    [HttpDelete("{id:int}")]
    public Task<Response<string>> DeleteProduct(int id)
    {
        return productService.DeleteProductAsync(id);
    }
    
}