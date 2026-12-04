using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sapp.Data;
using sapp.Models;
namespace sapp.Controllers;

[ApiController]
public class CreatingController : ControllerBase
{
    private readonly AppDbContext _context;
    public CreatingController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("create")]
    public async Task<IActionResult> CreateEntitys()
    {
        try
        {
            var user = new User { Name = "John Doe", Email = "pete@gmail.com" };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = ex.Message,
                InnerException = ex.InnerException?.Message
            });
        }
    }
}