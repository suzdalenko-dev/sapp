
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
        var users = await _context.Users.ToListAsync();
        var countUsers = await _context.Users.CountAsync();
        var connection = _context.Database.GetDbConnection();

        object? databaseInfo = null;
        var sqlSessions = new List<object>();

        if (canConnect)
        {
            await connection.OpenAsync();

            try
            {
                // 1. Información de la conexión actual
                await using (var command = connection.CreateCommand())
                {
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

                // 2. Sesiones y conexiones visibles desde SQL Server
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = """
                    SELECT
                        s.session_id AS SessionId,
                        c.connection_id AS ConnectionId,
                        s.login_name AS LoginName,
                        s.host_name AS HostName,
                        s.program_name AS ProgramName,
                        s.status AS SessionStatus,
                        c.net_transport AS Transport,
                        c.auth_scheme AS AuthenticationScheme,
                        c.connect_time AS ConnectedAt,
                        s.login_time AS LoginAt,
                        s.last_request_start_time AS LastRequestStart,
                        s.last_request_end_time AS LastRequestEnd,
                        c.last_read AS LastRead,
                        c.last_write AS LastWrite,
                        s.open_transaction_count AS OpenTransactions
                    FROM sys.dm_exec_sessions s
                    INNER JOIN sys.dm_exec_connections c
                        ON s.session_id = c.session_id
                    WHERE s.is_user_process = 1
                    ORDER BY c.connect_time DESC
                    """;

                    await using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        sqlSessions.Add(new
                        {
                            SessionId = reader["SessionId"],
                            ConnectionId = reader["ConnectionId"],
                            LoginName = reader["LoginName"],
                            HostName = reader["HostName"],
                            ProgramName = reader["ProgramName"],
                            SessionStatus = reader["SessionStatus"],
                            Transport = reader["Transport"],
                            AuthenticationScheme = reader["AuthenticationScheme"],
                            ConnectedAt = reader["ConnectedAt"],
                            LoginAt = reader["LoginAt"],
                            LastRequestStart = reader["LastRequestStart"],
                            LastRequestEnd = reader["LastRequestEnd"],
                            LastRead = reader["LastRead"],
                            LastWrite = reader["LastWrite"],
                            OpenTransactions = reader["OpenTransactions"]
                        });
                    }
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
                Details = databaseInfo,
                SqlSessions = sqlSessions,
                SqlSessionsCount = sqlSessions.Count
            },

            HttpRequest = httpInfo,

            Users = users,
            CountUsers = countUsers
        });
    }
}
