using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var letters = new[] {"AAAAA", "BBBBB", "CCCCC"};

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


// Comprobar conexión con Azure SQL
app.MapGet("/db-test", async (IConfiguration configuration) =>
{
    try
    {
        var connectionString = configuration.GetConnectionString("AzureSql");
        if (string.IsNullOrEmpty(connectionString))
        {
            return Results.Problem("No se encuentra la cadena de conexión AzureSql.");
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT DB_NAME()", connection);
        var databaseName = await command.ExecuteScalarAsync();
        return Results.Ok(new
        {
            Connected = true,
            Database = databaseName
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Error de conexión con Azure SQL",
            detail: ex.Message,
            statusCode: 500
        );
    }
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