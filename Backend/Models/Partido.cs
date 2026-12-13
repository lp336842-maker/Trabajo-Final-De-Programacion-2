namespace LigaBaloncesto.Api.Models;

public class Partido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Sede { get; set; } = string.Empty;
    public EstadoPartido Estado { get; set; } = EstadoPartido.Programado;
    public int EquipoLocalId { get; set; }
    public int EquipoVisitanteId { get; set; }
    public Equipo? EquipoLocal { get; set; }
    public Equipo? EquipoVisitante { get; set; }
    public Resultado? Resultado { get; set; }

    public Partido() { }

    public Partido(DateTime fecha, string sede, int equipoLocalId, int equipoVisitanteId)
    {
        if (equipoLocalId == equipoVisitanteId)
            throw new ArgumentException("Un equipo no puede jugar contra sí mismo.");

        Fecha = fecha;
        Sede = sede;
        EquipoLocalId = equipoLocalId;
        EquipoVisitanteId = equipoVisitanteId;
    }

   
    public void RegistrarResultado(int puntosLocal, int puntosVisitante)
    {
        RegistrarResultado(new Resultado(puntosLocal, puntosVisitante));
    }

    public void RegistrarResultado(Resultado resultado)
    {
        if (Estado == EstadoPartido.Finalizado)
            throw new InvalidOperationException("El partido ya tiene un resultado registrado.");

        resultado.PartidoId = Id;
        Resultado = resultado;
        Estado = EstadoPartido.Finalizado;
    }

    public Equipo? ObtenerGanador()
    {
        if (Resultado == null) return null;
        return Resultado.GanoLocal() ? EquipoLocal : EquipoVisitante;
    }
}