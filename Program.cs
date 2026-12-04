using Microsoft.Data.SqlClient;
using sapp.Interfaces;
using sapp.Services;

var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();


var connectionString = builder.Configuration.GetConnectionString("AzureSql")
    ?? throw new InvalidOperationException("No se encuentra la conexión AzureSql.");

builder.Services.AddScoped<IDatabaseDiagnosticsService>(serviceProvider => new DatabaseDiagnosticsService(
        connectionString,
        serviceProvider.GetRequiredService<ILogger<DatabaseDiagnosticsService>>()
    )
);


var app = builder.Build();  
    app.MapControllers();

if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var letters = new[] {"AA", "BB", "CCCCC"};

app.MapGet("/", () => {
    var forecast = Enumerable.Range(1, 3).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(0)),
            Random.Shared.Next(-10, 10), 
            letters[Random.Shared.Next(letters.Length)],
            'x'
        )
    ).ToArray();
    return forecast;
});


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary, object x){
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}


/*
App Service + Azure SQL Database


Mi propuesta es avanzar así:
1. CI/CD: comprender y modificar nuestro workflow YAML.
2. Configuración: aprender variables de entorno y secretos.
3. Base de datos: conectar nuestra API a Azure SQL.
4. Observabilidad: logs, métricas y Application Insights.
5. Docker: empaquetar la API en un contenedor.
6. Arquitectura: separar la API en servicios y estudiar comunicación entre ellos.
*/