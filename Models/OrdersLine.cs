namespace sapp.Models;

public class OrdersLine
{
    public int Id { get; set; }

    public string Articulo { get; set; } = "";
    public string? Descripcion { get; set; }

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }


    // Clave foránea del pedido
    public int OrderId { get; set; }

    // Navegación hacia el pedido
    public Orders Order { get; set; } = null!;

    // Clave foránea del tipo de IVA
    public int TipoIVAId { get; set; }

    // Navegación hacia el tipo de IVA
    public VATType VATType { get; set; } = null!;
}