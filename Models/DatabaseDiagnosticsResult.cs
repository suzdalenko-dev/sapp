namespace sapp.Models;

public class DatabaseDiagnosticsResult
{
    public bool Connected { get; set; }
    public string? Database { get; set; }
    public string? SqlUser  { get; set; }
    public string? Server { get; set; }
    public long ResponseTimeMs { get; set; }
    public string? Error { get; set; }
}