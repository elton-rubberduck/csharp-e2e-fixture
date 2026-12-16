using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Demo.Controllers;

[ApiController]
public class UsersController : ControllerBase
{
    private readonly string _connectionString;

    public UsersController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Users") ?? "";
    }

    [HttpGet("/users")]
    public string Find([FromQuery] string name)
    {
        return Lookup(name);
    }

    protected string Lookup(string userName)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT email FROM users WHERE name = @name", connection);
        command.Parameters.AddWithValue("@name", userName);
        using var reader = command.ExecuteReader();
        return reader.Read() ? reader.GetString(0) : "";
    }
}
