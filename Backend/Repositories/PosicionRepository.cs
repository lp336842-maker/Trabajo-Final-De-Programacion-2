using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Repositories;

public interface IPosicionRepository : IRepository<Posicion>
{
    Task<Posicion?> ObtenerPorEquipoAsync(int equipoId);
    Task<List<Posicion>> ObtenerTablaAsync();
}

public class PosicionRepository : Repository<Posicion>, IPosicionRepository
{
    public PosicionRepository(LigaDbContext context) : base(context) { }

    public async Task<Posicion?> ObtenerPorEquipoAsync(int equipoId) =>
        await _dbSet.FirstOrDefaultAsync(p => p.EquipoId == equipoId);

    public async Task<List<Posicion>> ObtenerTablaAsync() =>
        await _dbSet.Include(p => p.Equipo)
                    .OrderByDescending(p => p.Puntos)
                    .ThenByDescending(p => p.PuntosAFavor - p.PuntosEnContra)
                    .ToListAsync();
}