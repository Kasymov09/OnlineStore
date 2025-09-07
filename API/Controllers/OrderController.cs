using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/order")]
public class OrderController
{
    private readonly IOrderService _orderService = new OrderService();

    [HttpGet]
    public Task<Response<List<Order>>> GetAll()
    {
        return _orderService.GetOrdersAsync();
    }

    [HttpGet("{id:int}")]
    public Task<Response<Order?>> Get(int id)
    {
        return _orderService.GetOrderByIdAsync(id);
    }

    [HttpPost]
    public Task<Response<string>> Post(int id, Order order)
    {
        return _orderService.AddOrderAsync(order);
    }

    [HttpPut("{id:int}")]
    public Task<Response<string>> Update(int id, Order order)
    {
        return _orderService.UpdateOrderAsync(order);
    }

    [HttpDelete("{id:int}")]
    public Task<Response<string>> Delete(int id)
    {
        return _orderService.DeleteOrderAsync(id);
    }
}