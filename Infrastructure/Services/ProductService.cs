using Dapper;
using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly DbContext _context = new();
    
    public async Task<Response<List<Product>>> GetProductsAsync()
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Products";
            var result =  await connection.QueryAsync<Product>(query);

            return Response<List<Product>>.Ok(result.ToList());
        }
    }

    public async Task<Response<Product?>> GetProductByIdAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Products WHERE Id = @id";
            var result = await connection.QueryFirstOrDefaultAsync<Product>(query, new { id });
            return result == null
                ?  Response<Product?>.Fail(400, "Product not found")
                :  Response<Product?>.Ok(result);
        }
    }

    public async Task<Response<string>> AddProductAsync(Product product)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "INSERT INTO Products (Name, price, description, category, stockquantity, manufacturer) VALUES (@name, @price,  @description, @category, @stockquantity, @manufacturer)";
            var result = await connection.ExecuteAsync(query, product);
            return result == 0
                ?  Response<string>.Fail(400, "Product not found")
                : Response<string>.Passed("Product added");
        }
    }

    public async Task<Response<string>> UpdateProductAsync(Product product)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "update products set name=@name, price=@price,  description=@description, category=@category, stockquantity=@stockquantity where Id=@id";
            var result = await connection.ExecuteAsync(query, product);
            
            return result == 0
                ?  Response<string>.Fail(400, "Product not found")
                :  Response<string>.Passed("successful updated product");
        }
    }

    public async Task<Response<string>> DeleteProductAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "DELETE FROM Products WHERE Id=@id";
            var result = await connection.ExecuteAsync(query, new { id });
            
            return result == 0
                ?  Response<string>.Fail(400, "Product not found")
                :  Response<string>.Passed("successful deleted product");
        }
    }
    
}