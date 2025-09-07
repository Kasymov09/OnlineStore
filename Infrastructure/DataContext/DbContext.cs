using Npgsql;

namespace Infrastructure.DataContext;

public class DbContext
{
    private const string connectionString = "Server=localhost;Database=onlinestoredb;Port=5432;Username=postgres;Password=12345;";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}