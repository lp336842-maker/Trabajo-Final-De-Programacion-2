using LigaBaloncesto.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Data;

public class LigaDbContext : DbContext
{
    public LigaDbContext(DbContextOptions<LigaDbContext> options) : base(options) { }

    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Jugador> Jugadores => Set<Jugador>();
    public DbSet<Entrenador> Entrenadores => Set<Entrenador>();
    public DbSet<Partido> Partidos => Set<Partido>();
    public DbSet<Resultado> Resultados => Set<Resultado>();
    public DbSet<Posicion> Posiciones => Set<Posicion>();

    public DbSet<Estadio> Estadios => Set<Estadio>();
    public DbSet<Temporada> Temporadas => Set<Temporada>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipo>()
            .HasOne(e => e.Entrenador)
            .WithOne()
            .HasForeignKey<Entrenador>(en => en.EquipoId);

        modelBuilder.Entity<Partido>()
            .HasOne(p => p.EquipoLocal)
            .WithMany()
            .HasForeignKey(p => p.EquipoLocalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Partido>()
            .HasOne(p => p.EquipoVisitante)
            .WithMany()
            .HasForeignKey(p => p.EquipoVisitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Partido>()
            .Property(p => p.Estado)
            .HasConversion<string>();

        modelBuilder.Entity<Posicion>()
            .HasOne(p => p.Equipo)
            .WithOne()
            .HasForeignKey<Posicion>(p => p.EquipoId);
    }
}