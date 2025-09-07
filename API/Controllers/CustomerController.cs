using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/customer")]
public class CustomerController
{
    private readonly ICustomerService _customerService = new CustomerService();

    [HttpGet]
    public Task<Response<List<Customer>>> GetCustomers()
    {
        return _customerService.GetAllCustomersAsync();
    }

    [HttpGet("{id:int}")]
    public Task<Response<Customer>> GetCustomer(int id)
    {
        return _customerService.GetCustomerByIdAsync(id);
    }

    [HttpPost]
    public Task<Response<string>> CreateCustomer(Customer customer)
    {
        return _customerService.AddCustomerAsync(customer);
    }
    
    [HttpPut("{id:int}")]
    public Task<Response<string>> UpdateCustomer(Customer customer)
    {
        return _customerService.UpdateCustomerAsync(customer);
    }

    [HttpDelete("{id:int}")]
    public Task<Response<string>> DeleteCustomer(int id)
    {
        return _customerService.DeleteCustomerAsync(id);
    }
}