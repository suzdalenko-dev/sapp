using sapp.Interfaces;
using sapp.Models;

namespace sapp.Services;

public class DatabaseDiagnosticsService : IDatabaseDiagnosticsService
{
    private readonly string _connectionString;

    public DatabaseDiagnosticsService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Task<DatabaseDiagnosticsResult> CheckConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}