namespace TeamShirts_Razor.Models;

public class Camiseta
{
    public int Id { get; set; }

    public string Equipo { get; set; } = string.Empty;

    public string Talla { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public string Color { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Liga { get; set; } = string.Empty;
}