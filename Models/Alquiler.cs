namespace proyecto5.Models;

public class Alquiler
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AutoId { get; set; }
    public string FechaInicio { get; set; } = "";
    public string? FechaFin { get; set; }
    public double Precio { get; set; }
}
