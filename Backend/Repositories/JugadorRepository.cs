using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Repositories;

public interface IJugadorRepository : IRepository<Jugador>
{
    Task<List<Jugador>> BuscarPorNombreAsync(string nombre);
    Task<List<Jugador>> ObtenerPorEquipoAsync(int equipoId);
}

public class JugadorRepository : Repository<Jugador>, IJugadorRepository
{
    public JugadorRepository(LigaDbContext context) : base(context) { }

    public async Task<List<Jugador>> BuscarPorNombreAsync(string nombre) =>
        await _dbSet.Where(j => j.Nombre.Contains(nombre) || j.Apellido.Contains(nombre))
                    .ToListAsync();

    public async Task<List<Jugador>> ObtenerPorEquipoAsync(int equipoId) =>
        await _dbSet.Where(j => j.EquipoId == equipoId).ToListAsync();
}