using Domain.Entities;
using Infrastructure.ApiResponses;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    Task<Response<List<Order>>> GetOrdersAsync();
    Task<Response<Order?>> GetOrderByIdAsync(int id);
    Task<Response<string>> AddOrderAsync(Order order);
    Task<Response<string>> UpdateOrderAsync(Order order);
    Task<Response<string>> DeleteOrderAsync(int id);
}