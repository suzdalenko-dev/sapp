using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sapp.Data;
namespace sapp.Controllers;

[ApiController]
public class DbTestController : ControllerBase
{
    private readonly AppDbContext _context;
    public DbTestController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("db-test")]
    public async Task<IActionResult> GetTest()
    {
        bool canConnect = await _context.Database.CanConnectAsync();
        var users       = await _context.Users.ToListAsync();
        var countUsers  = await _context.Users.CountAsync();
        var connection  = _context.Database.GetDbConnection();
        object? databaseInfo = null;

        if (canConnect)
        {
            await connection.OpenAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = """
                SELECT
                    DB_NAME() AS DatabaseName,
                    @@SERVERNAME AS ServerName,
                    SUSER_SNAME() AS SqlUser,
                    ORIGINAL_LOGIN() AS OriginalLogin,
                    HOST_NAME() AS ClientHostName,
                    APP_NAME() AS ApplicationName,
                    CONNECTIONPROPERTY('client_net_address') AS ClientIP,
                    CONNECTIONPROPERTY('local_net_address') AS ServerIP,
                    CONNECTIONPROPERTY('local_tcp_port') AS ServerPort,
                    CONNECTIONPROPERTY('net_transport') AS Transport,
                    CONNECTIONPROPERTY('auth_scheme') AS AuthenticationScheme,
                    @@VERSION AS SqlVersion
                """;

                await using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    databaseInfo = new
                    {
                        DatabaseName = reader["DatabaseName"],
                        ServerName = reader["ServerName"],
                        SqlUser = reader["SqlUser"],
                        OriginalLogin = reader["OriginalLogin"],
                        ClientHostName = reader["ClientHostName"],
                        ApplicationName = reader["ApplicationName"],
                        ClientIP = reader["ClientIP"],
                        ServerIP = reader["ServerIP"],
                        ServerPort = reader["ServerPort"],
                        Transport = reader["Transport"],
                        AuthenticationScheme = reader["AuthenticationScheme"],
                        SqlVersion = reader["SqlVersion"]
                    };
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        var httpInfo = new
        {
            ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
            ClientPort = HttpContext.Connection.RemotePort,

            ServerIP = HttpContext.Connection.LocalIpAddress?.ToString(),
            ServerPort = HttpContext.Connection.LocalPort,

            Authenticated = User.Identity?.IsAuthenticated,
            AuthenticatedUser = User.Identity?.Name,

            HttpMethod = Request.Method,
            Path = Request.Path.Value,
            Scheme = Request.Scheme,
            Host = Request.Host.Value,

            UserAgent = Request.Headers.UserAgent.ToString(),
            Referer = Request.Headers.Referer.ToString()
        };

        return Ok(new
        {
            Connected = canConnect,

            Application = new
            {
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                MachineName = Environment.MachineName
            },

            Database = new
            {
                Provider = _context.Database.ProviderName,
                ConnectionState = connection.State.ToString(),
                DataSource = connection.DataSource,
                DatabaseName = connection.Database,
                Details = databaseInfo
            },

            HttpRequest = httpInfo,

            Users = users,
            CountUsers = countUsers
        });
    }

}