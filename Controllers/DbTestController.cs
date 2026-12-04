using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sapp.Data;
namespace sapp.Controllers;

[ApiController]
public class DbTestController : ControllerBase
{
    private readonly AppDbContext _context;
    public DbTestController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("db-test")]
    public async Task<IActionResult> GetTest()
    {
        bool canConnect = await _context.Database.CanConnectAsync();

        return Ok(new
        {
            Connected = canConnect
        });
    }

    [HttpGet("db-users")]
    public async Task<IActionResult> GetUsers()
    {
        var users    = await _context.Users.ToListAsync();
        return Ok(new
        {
            Connected = true,
            listUsers = users
        });
    }
    
}