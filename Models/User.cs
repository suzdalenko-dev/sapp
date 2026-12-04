namespace sapp.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    
    // Un usuario puede tener muchos pedidos
    public ICollection<Orders> Orders { get; set; } = new List<Orders>();
}