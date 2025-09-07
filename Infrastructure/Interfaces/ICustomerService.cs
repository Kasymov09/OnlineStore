using Domain.Entities;
using Infrastructure.ApiResponses;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    Task<Response<List<Customer>>> GetAllCustomersAsync();
    Task<Response<Customer?>> GetCustomerByIdAsync(int id);
    Task<Response<string>>  AddCustomerAsync(Customer customer);
    Task<Response<string>> UpdateCustomerAsync(Customer customer);
    Task<Response<string>> DeleteCustomerAsync(int id);
}