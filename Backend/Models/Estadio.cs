namespace LigaBaloncesto.Api.Models;

public class Estadio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public DateTime FechaFundacion { get; set; }
    public string Historia { get; set; } = string.Empty;
    public string? EstadioAnterior { get; set; }
    public string? Foto { get; set; }
}
