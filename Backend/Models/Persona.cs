namespace LigaBaloncesto.Api.Models;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }

    protected Persona() { }

    protected Persona(string nombre, string apellido, DateTime fechaNacimiento)
    {
        Nombre = nombre;
        Apellido = apellido;
        FechaNacimiento = fechaNacimiento;
    }

    public string ObtenerNombreCompleto() => $"{Nombre} {Apellido}";

    public abstract string ObtenerRol();
}