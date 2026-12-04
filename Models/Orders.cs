using Microsoft.EntityFrameworkCore;
namespace sapp.Models;

public class Orders
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateTime OrderDate { get; set; }

    [Precision(18, 2)]
    public decimal TotalAmount { get; set; }

    // Clave foránea del usuario
    public int UserId { get; set; }

    // Navegación hacia el usuario
    public User User { get; set; } = null!;

    // Un pedido puede tener muchas líneas
    public ICollection<OrdersLine> OrderLines { get; set; } = new List<OrdersLine>();
}

/*
var result = await (
    from u in _context.Users
    join o in _context.Orders
        on u.Id equals o.UserId
    where u.Id == 1
    select new
    {
        UserName = u.Name,
        OrderNumber = o.OrderNumber,
        TotalAmount = o.TotalAmount
    }
).ToListAsync();


var result = await _context.Users
    .Where(u => u.Id == 1)
    .Select(u => new
    {
        UserName = u.Name,

        TotalOrders = _context.Orders
            .Where(o => o.UserId == u.Id)
            .Where(o => o.TotalAmount > aqui calculo la media de todos los usuarios)
            .Select(o => o.TotalAmount)
            .Sum()
    })
    .ToListAsync();

*/
