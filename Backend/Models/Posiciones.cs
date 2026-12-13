namespace LigaBaloncesto.Api.Models;

public class Posicion
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public int Jugados { get; set; }
    public int Ganados { get; set; }
    public int Perdidos { get; set; }
    public int PuntosAFavor { get; set; }
    public int PuntosEnContra { get; set; }
    public int Puntos { get; set; }

    public Posicion() { }

    public Posicion(int equipoId)
    {
        EquipoId = equipoId;
    }

    public void ActualizarConResultado(int puntosAFavor, int puntosEnContra)
    {
        Jugados++;
        PuntosAFavor += puntosAFavor;
        PuntosEnContra += puntosEnContra;

        if (puntosAFavor > puntosEnContra)
        {
            Ganados++;
            Puntos += 2; 
        }
        else
        {
            Perdidos++;
            Puntos += 1; 
        }
    }
}