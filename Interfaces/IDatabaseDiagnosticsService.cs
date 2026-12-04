using sapp.Models;
namespace sapp.Interfaces;

public interface IDatabaseDiagnosticsService
{
    Task<DatabaseDiagnosticsResult> CheckConnectionAsync(
        CancellationToken cancellationToken = default
    );
}