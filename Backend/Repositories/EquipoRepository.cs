using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Repositories;

public interface IEquipoRepository : IRepository<Equipo> { }

public class EquipoRepository : Repository<Equipo>, IEquipoRepository
{
    public EquipoRepository(LigaDbContext context) : base(context) { }

    public override async Task<List<Equipo>> GetAllAsync() =>
        await _dbSet.Include(e => e.Entrenador).Include(e => e.Jugadores).ToListAsync();

    public override async Task<Equipo?> GetByIdAsync(int id) =>
        await _dbSet.Include(e => e.Entrenador).Include(e => e.Jugadores)
                    .FirstOrDefaultAsync(e => e.Id == id);
}