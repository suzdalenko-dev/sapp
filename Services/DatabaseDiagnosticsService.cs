using sapp.Interfaces;
using sapp.Models;
namespace sapp.Services;

public class DatabaseDiagnosticsService : IDatabaseDiagnosticsService
{
    public DatabaseDiagnosticsService(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public Task<DatabaseDiagnosticsResult> CheckConnectionAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public interface IDatabaseDiagnosticsService
{
}