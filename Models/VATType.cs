namespace sapp.Models;

public class VATType
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public decimal Porcentaje { get; set; }

    // Un tipo de IVA puede estar asociado a muchas líneas
    public ICollection<OrdersLine> LineasPedido { get; set; } = new List<OrdersLine>();
}