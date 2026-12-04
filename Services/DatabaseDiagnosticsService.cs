using sapp.Interfaces;
using sapp.Models;
namespace sapp.Services;

public class DatabaseDiagnosticsService : IDatabaseDiagnosticsService
{
    private string connectionString;
    private ILogger<DatabaseDiagnosticsService> logger;

    public DatabaseDiagnosticsService(string connectionString, ILogger<DatabaseDiagnosticsService> logger)
    {
        this.connectionString = connectionString;
        this.logger = logger;
    }

    public Task<DatabaseDiagnosticsResult> CheckConnectionAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}