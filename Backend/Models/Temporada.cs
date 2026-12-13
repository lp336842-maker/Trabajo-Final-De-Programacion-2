namespace LigaBaloncesto.Api.Models;

public class Temporada
{
    public int Id { get; set; }
    public int Anio { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public int Ganados { get; set; }
    public int Perdidos { get; set; }
    public bool Campeon { get; set; }
}
