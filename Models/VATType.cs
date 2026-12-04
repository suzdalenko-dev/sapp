using Microsoft.EntityFrameworkCore;
namespace sapp.Models;

public class VATType
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    [Precision(18, 2)]
    public decimal Porcentaje { get; set; }

    // Un tipo de IVA puede estar asociado a muchas líneas
    public ICollection<OrdersLine> OrderLines { get; set; } = new List<OrdersLine>();
}