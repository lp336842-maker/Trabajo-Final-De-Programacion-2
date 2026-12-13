namespace LigaBaloncesto.Api.Models;

public class Resultado
{
    public int Id { get; set; }
    public int PartidoId { get; set; }
    public int PuntosLocal { get; set; }
    public int PuntosVisitante { get; set; }

    public Resultado() { }

    public Resultado(int puntosLocal, int puntosVisitante)
    {
        if (puntosLocal == puntosVisitante)
            throw new ArgumentException("En baloncesto no puede haber empate.");

        PuntosLocal = puntosLocal;
        PuntosVisitante = puntosVisitante;
    }

    public bool GanoLocal() => PuntosLocal > PuntosVisitante;

    public int ObtenerDiferencia() => Math.Abs(PuntosLocal - PuntosVisitante);
}