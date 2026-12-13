using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;

namespace LigaBaloncesto.Api.Repositories;

public interface IEntrenadorRepository : IRepository<Entrenador> { }

public class EntrenadorRepository : Repository<Entrenador>, IEntrenadorRepository
{
    public EntrenadorRepository(LigaDbContext context) : base(context) { }
}