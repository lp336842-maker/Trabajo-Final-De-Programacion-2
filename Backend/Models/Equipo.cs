namespace LigaBaloncesto.Api.Models;

public class Equipo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public DateTime FechaFundacion { get; set; }
    public string? Logo { get; set; }
    public string? Color { get; set; }
    public string? Pais { get; set; }
    public string? Provincia { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public Entrenador? Entrenador { get; set; }
    public List<Jugador> Jugadores { get; set; } = new();

    public Equipo() { }

    public Equipo(string nombre, string ciudad, DateTime fechaFundacion)
    {
        Nombre = nombre;
        Ciudad = ciudad;
        FechaFundacion = fechaFundacion;
    }

    public void AgregarJugador(Jugador jugador)
    {
        if (Jugadores.Any(j => j.Dorsal == jugador.Dorsal))
            throw new InvalidOperationException("Ya existe un jugador con ese dorsal en el equipo.");

        jugador.EquipoId = Id;
        Jugadores.Add(jugador);
    }

    public bool RemoverJugador(Jugador jugador) => Jugadores.Remove(jugador);

    public List<Jugador> ObtenerPlantilla() => Jugadores.OrderBy(j => j.Dorsal).ToList();
}