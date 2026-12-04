using sapp.Interfaces;
using sapp.Models;
namespace sapp.Services;

public class DatabaseDiagnosticsService : IDatabaseDiagnosticsService
{
    public Task<DatabaseDiagnosticsResult> CheckConnectionAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}