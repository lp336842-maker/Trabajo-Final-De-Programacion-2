namespace LigaBaloncesto.Api.Models;

public class Jugador : Persona
{
    public int Dorsal { get; set; }
    public string Posicion { get; set; } = string.Empty;
    public double Altura { get; set; }
    public string? Foto { get; set; }
    public int EquipoId { get; set; }

    public Jugador() { }

    public Jugador(string nombre, string apellido, DateTime fechaNacimiento,
                   int dorsal, string posicion)
        : base(nombre, apellido, fechaNacimiento)
    {
        Dorsal = dorsal;
        Posicion = posicion;
    }

    public override string ObtenerRol() => "Jugador";
}