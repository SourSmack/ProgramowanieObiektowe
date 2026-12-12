using System.Data.Common;
using Hygrotherm.DAL.Options;
using Hygrotherm.DAL.Seed;
using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL.Context;

public class HygroDbContext(DbContextOptions<HygroDbContext> options) : DbContext(options)
{
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Drone> Drones => Set<Drone>();
    public DbSet<ScanSession> ScanSessions => Set<ScanSession>();
    public DbSet<Measurement> Measurements => Set<Measurement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // refleksja: EF wyszukuje wszystkie klasy IEntityTypeConfiguration<T> w tym assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HygroDbContext).Assembly);
        SampleData.ApplyHasData(modelBuilder);
    }

    /// <summary>Wspólna konfiguracja: używa jej broker EF, fabryka design-time i testy.</summary>
    /// <param name="connection">
    /// Otwarte połączenie dla bazy w pamięci: SQLite trzyma dane tylko, dopóki połączenie jest otwarte.
    /// </param>
    public static DbContextOptions<HygroDbContext> CreateOptions(DataSourceOptions source, int seedDays = SampleData.DefaultDays,
        DbConnection? connection = null)
    {
        var builder = new DbContextOptionsBuilder<HygroDbContext>();

        // Baza w pamięci to SQLite ":memory:", a nie provider EF InMemory: ten nie obsługuje
        // typów złożonych (Point3D, BoundingBox3D) i Microsoft odradza go w testach.
        _ = source.Kind switch
        {
            DataSourceKind.LocalSqlite or DataSourceKind.InMemory when connection is not null => builder.UseSqlite(connection),
            DataSourceKind.LocalSqlite or DataSourceKind.InMemory => builder.UseSqlite(source.ConnectionString),
            _ => throw new NotSupportedException($"HygroDbContext nie obsługuje źródła {source.Kind}.")
        };

        // seedDays = 0: tylko budynki i pokoje, bez historycznych przelotów (szybkie testy)
        builder.UseSeeding((ctx, _) => SampleData.Seed(ctx, seedDays));
        builder.UseAsyncSeeding((ctx, _, ct) => SampleData.SeedAsync(ctx, seedDays, ct));

        return builder.Options;
    }
}
