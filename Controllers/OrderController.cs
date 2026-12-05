
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sapp.Data;
using sapp.Models;

namespace sapp.Controllers;

[ApiController]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("create-data")]
    public async Task<IActionResult> CreateOrder()
    {
        // 1. Buscar todos los usuarios
        var users = await _context.Users.ToListAsync();

        if (users.Count == 0)
        {
            return BadRequest("No hay usuarios registrados.");
        }

        // 2. Buscar los tipos de IVA existentes
        var vatTypes = await _context.VATTypes.ToListAsync();

        if (vatTypes.Count > 4)
        {
            return BadRequest("No puede haber más de cuatro tipos de IVA.");
        }

        // 3. Definir los cuatro tipos de IVA
        var defaultVatTypes = new[]
        {
            new VATType { Nombre = "IVA 0%", Porcentaje = 0m },
            new VATType { Nombre = "IVA 4%", Porcentaje = 4m },
            new VATType { Nombre = "IVA 10%", Porcentaje = 10m },
            new VATType { Nombre = "IVA 21%", Porcentaje = 21m }
        };

        // 4. Crear los tipos de IVA que falten
        foreach (var defaultVat in defaultVatTypes)
        {
            bool exists = vatTypes.Any(v =>
                v.Porcentaje == defaultVat.Porcentaje);

            if (!exists)
            {
                _context.VATTypes.Add(defaultVat);
                vatTypes.Add(defaultVat);
            }
        }

        // Guardar los nuevos tipos de IVA
        await _context.SaveChangesAsync();

        // 5. Elegir un usuario aleatorio
        var user = users[Random.Shared.Next(users.Count)];

        // 6. Elegir dos tipos de IVA aleatorios
        var vat1 = vatTypes[Random.Shared.Next(vatTypes.Count)];
        var vat2 = vatTypes[Random.Shared.Next(vatTypes.Count)];

        // 7. Crear el pedido
        var order = new Orders
        {
            OrderNumber = Guid.NewGuid().ToString("N")[..10],
            OrderDate = DateTime.Now,
            UserId = user.Id,

            OrderLines = new List<OrdersLine>
            {
                new OrdersLine
                {
                    Articulo = "Teclado",
                    Descripcion = "Teclado mecánico",
                    Cantidad = 2,
                    PrecioUnitario = 45.00m,
                    TipoIVAId = vat1.Id
                },
                new OrdersLine
                {
                    Articulo = "Ratón",
                    Descripcion = "Ratón inalámbrico",
                    Cantidad = 1,
                    PrecioUnitario = 25.00m,
                    TipoIVAId = vat2.Id
                }
            }
        };

        // 8. Calcular el importe total incluyendo IVA
        order.TotalAmount = order.OrderLines.Sum(line =>
        {
            var vat = vatTypes.First(v => v.Id == line.TipoIVAId);

            return line.Cantidad * line.PrecioUnitario *
                   (1 + vat.Porcentaje / 100);
        });

        // 9. Guardar el pedido y sus líneas
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // 10. Devolver el resultado
        return Ok(new
        {
            Message = "Pedido creado correctamente",

            User = new
            {
                user.Id,
                user.Name,
                user.Email
            },

            VatTypes = vatTypes.Select(v => new
            {
                v.Id,
                v.Nombre,
                v.Porcentaje
            }),

            Order = new
            {
                order.Id,
                order.OrderNumber,
                order.OrderDate,
                order.TotalAmount,
                order.UserId,
                OrderLines = order.OrderLines.Select(line => new
                {
                    line.Id,
                    line.Articulo,
                    line.Descripcion,
                    line.Cantidad,
                    line.PrecioUnitario,
                    line.TipoIVAId
                })
            }
        });
    }
}
