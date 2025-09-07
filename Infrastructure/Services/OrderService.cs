using Dapper;
using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly DbContext _context = new();
    
    public async Task<Response<List<Order>>> GetOrdersAsync()
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Orders;";
            var result = await connection.QueryAsync<Order>(query);
            
            return Response<List<Order>>.Ok(result.ToList());
        }
    }

    public async Task<Response<Order?>> GetOrderByIdAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Orders WHERE Id = @Id;";
            var result = await connection.QueryFirstOrDefaultAsync<Order>(query, new { id });
            
            return result == null
                ? Response<Order?>.Fail(400, "Order not found")
                :  Response<Order?>.Ok(result);
        }
    }

    public async Task<Response<string>> AddOrderAsync(Order order)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "insert into Orders(customerId, productId, quantity, totalprice, status, orderdate) values (@customerId, @productId, @quantity, @totalprice, @status, @orderdate)";
            var result = await connection.ExecuteAsync(query, order);
            
            return result == 0
                ? Response<string>.Fail(400, "Order not found")
                : Response<string>.Passed("Added order");
        }
    }

    public async Task<Response<string>> UpdateOrderAsync(Order order)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "update orders set customerId=@customerId, productId=@productId, quantity=@quantity, totalprice=@totalprice, status=@status, orderdate=@orderdate";
            var result = await connection.ExecuteAsync(query, order);
            
            return result == 0
                ?  Response<string>.Fail(400, "Order not found")
                : Response<string>.Passed("Updated order");
        }
    }

    public async Task<Response<string>> DeleteOrderAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "delete from Orders where Id = @id";
            var result = await connection.ExecuteAsync(query, new { id });
            
            return result == 0
                ?  Response<string>.Fail(400, "Order not found")
                : Response<string>.Passed("Deleted order");
        }
    }
}