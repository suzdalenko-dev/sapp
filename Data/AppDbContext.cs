using sapp.Models;
using Microsoft.EntityFrameworkCore;
namespace sapp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Orders> Orders { get; set; } = null!;
}

/*
    dotnet ef migrations add InitialCreate
    dotnet ef database update
*/