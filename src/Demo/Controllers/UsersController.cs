using System.Diagnostics;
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
        var query = "SELECT email FROM users WHERE  name LIKE '" + userName + "%'";
        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        return reader.Read() ? reader.GetString(0) : "";
    }

    [HttpGet("/users/export")]
    public string Export([FromQuery] string format)
    {
        using var process = Process.Start("sh", "-c \"export-users --format " + format + "\"");
        return process!.StandardOutput.ReadToEnd();
    }
}
