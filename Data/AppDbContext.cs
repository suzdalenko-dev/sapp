using sapp.Models;
using Microsoft.EntityFrameworkCore;
namespace sapp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Orders> Orders { get; set; } = null!;
    public DbSet<OrdersLine> OrdersLines { get; set; } = null!;
    public DbSet<VATType> VATTypes { get; set; } = null!;
}

/*
    dotnet ef migrations add InitialCreate
    dotnet ef database update

    Authentication=Active Directory Default (Microsoft Entra ID)
*/
/*
    Qué aprendería a continuación
    Para preparar la parte de Azure de la oferta de Netkia, seguiría este orden:
    1. App Service: configuración, variables de entorno, logs y despliegues.
    2. Azure SQL: permisos, conexiones, migraciones y copias de seguridad.
    3. Application Insights: monitorización, excepciones y rendimiento.
    4. Docker: contenerizar tu API.
    5. Azure Container Apps: desplegar la misma API mediante contenedores.
    6. Microservicios: separar funcionalidades y estudiar cómo se comunican.

«¿Has desplegado aplicaciones .NET en Azure?»
    Podrás explicar que has trabajado con:
    1. ASP.NET Core Web API.
    2. Azure App Service.
    3. Azure SQL Database.
    4. Autenticación mediante Microsoft Entra ID.
    5. Identidad administrada.
    6. GitHub Actions para CI/CD.
    7. Entity Framework Core y migraciones.


Qué haría con nuestro proyecto sapp
    No abandonaría la arquitectura actual. La utilizaría como punto de partida para aprender progresivamente:
    1. Ahora: App Service + Azure SQL
       Ya tienes tu API desplegada y conectada a la base de datos.
    2. Docker en Windows
       Crearíamos un Dockerfile para empaquetar exactamente la misma API y ejecutarla localmente.
    3. Docker Compose
       Aprenderíamos a ejecutar varios contenedores juntos, por ejemplo, API y base de datos.
    4. Kubernetes local
       Aprenderíamos Pods, Deployments, Services, ConfigMaps y Secrets.
    5. Azure AKS
       Finalmente, desplegaríamos los contenedores en Kubernetes administrado.

Área de la oferta	Situación actual
    C# y .NET	    Base práctica   API ASP.NET Core, controladores, EF Core y LINQ
    Git	            Base práctica   Repositorio y flujo de publicación
    Azure	        Base práctica   App Service y Azure SQL
    
    Arquitectura distribuida	Por aprender
     Separar aplicaciones y servicios

    Microservicios	Por aprender
     Comunicación entre servicios
    
    Escalabilidad y resiliencia	Por aprender
     Réplicas, fallos y recuperación
    
    Observabilidad	Por aprender
     Logs, métricas, alertas y Application Insights
    
    SOLID y Clean Code	Por profundizar
     Aplicarlos al proyecto
    
    Patrones de diseño	Por aprender
     Aplicarlos donde tengan sentido
    
    Mensajería	Por aprender
     RabbitMQ o Azure Service Bus
    
    Docker y Kubernetes	Por aprender
     Contenedores y orquestación
    
    DDD y Arquitectura Hexagonal	Por aprender
     Diseño y organización del código
    
    Testing	Por aprender
     Pruebas unitarias y de integración

*/