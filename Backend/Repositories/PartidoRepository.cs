using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Repositories;

public interface IPartidoRepository : IRepository<Partido>
{
    Task<List<Partido>> ObtenerPorEquipoAsync(int equipoId);
}

public class PartidoRepository : Repository<Partido>, IPartidoRepository
{
    public PartidoRepository(LigaDbContext context) : base(context) { }

    public override async Task<List<Partido>> GetAllAsync() =>
        await _dbSet.Include(p => p.EquipoLocal)
                    .Include(p => p.EquipoVisitante)
                    .Include(p => p.Resultado)
                    .OrderBy(p => p.Fecha)
                    .ToListAsync();

    public override async Task<Partido?> GetByIdAsync(int id) =>
        await _dbSet.Include(p => p.EquipoLocal)
                    .Include(p => p.EquipoVisitante)
                    .Include(p => p.Resultado)
                    .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Partido>> ObtenerPorEquipoAsync(int equipoId) =>
        await _dbSet.Include(p => p.EquipoLocal)
                    .Include(p => p.EquipoVisitante)
                    .Include(p => p.Resultado)
                    .Where(p => p.EquipoLocalId == equipoId || p.EquipoVisitanteId == equipoId)
                    .OrderBy(p => p.Fecha)
                    .ToListAsync();
}