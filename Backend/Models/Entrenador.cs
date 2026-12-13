namespace LigaBaloncesto.Api.Models;

public class Entrenador : Persona
{
    public int AniosExperiencia { get; set; }
    public int EquipoId { get; set; }

    public Entrenador() { }

    public Entrenador(string nombre, string apellido, DateTime fechaNacimiento,
                      int aniosExperiencia)
        : base(nombre, apellido, fechaNacimiento)
    {
        AniosExperiencia = aniosExperiencia;
    }

    public override string ObtenerRol() => "Entrenador";
}