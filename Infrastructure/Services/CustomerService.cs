using Dapper;
using Domain.Entities;
using Infrastructure.ApiResponses;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly DbContext _context = new();
    
    public async Task<Response<List<Customer>>> GetAllCustomersAsync()
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Customers;";
            var result = await connection.QueryAsync<Customer>(query);
            return Response<List<Customer>>.Ok(result.ToList());
        }
    }

    public async Task<Response<Customer?>> GetCustomerByIdAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "SELECT * FROM Customers WHERE Id = @Id;";
            var result = await connection.QueryFirstOrDefaultAsync<Customer>(query, new { id });
            return result == null
                ? Response<Customer?>.Fail(400, "Customer not found")
                : Response<Customer?>.Ok(result);
        }
    }

    public async Task<Response<string>> AddCustomerAsync(Customer customer)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "INSERT INTO Customers (firstname, lastname, email, phone, address,  registrationdate) VALUES (@firstname, @lastname, @email, @phone, @address, @registrationdate);";
            var result = await connection.ExecuteAsync(query, customer);
            return result == 0
                ? Response<string>.Fail(400, "Customer not found")
                : Response<string>.Passed("Added Customer");
        }
    }

    public async Task<Response<string>> UpdateCustomerAsync(Customer customer)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "update Customers set firstname=@firstname, lastname=@lastname, email=@email, phone=@phone, address=@address, registrationdate=@registrationdate;";
            var result = await connection.ExecuteAsync(query, customer);
            return result == 0
                ? Response<string>.Fail(400, "Customer not found")
                : Response<string>.Passed("Updated Customer");
        }
    }

    public async Task<Response<string>> DeleteCustomerAsync(int id)
    {
        using (var connection = _context.GetConnection())
        {
            connection.Open();
            var query = "DELETE FROM Customers WHERE Id = @Id;";
            var result = await connection.ExecuteAsync(query, new { id });
            return result == 0
                ? Response<string>.Fail(400, "Customer not found")
                : Response<string>.Passed("Deleted Customer");
        }
    }
}