using System.Data.Common;
using Hygrotherm.DAL.Database.Seed;
using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hygrotherm.DAL.Database;

public class HamDbContext(DbContextOptions<HamDbContext> options) : DbContext(options)
{
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Drone> Drones => Set<Drone>();
    public DbSet<ScanSession> ScanSessions => Set<ScanSession>();
    public DbSet<Measurement> Measurements => Set<Measurement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // refleksja: EF wyszukuje wszystkie klasy IEntityTypeConfiguration<T> w tym assembly (EntitiesMaker)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HamDbContext).Assembly);
        SampleData.ApplyHasData(modelBuilder);
    }

    /// <summary>Plik SQLite (connection string).</summary>
    public static DbContextOptions<HamDbContext> CreateOptions(string connectionString, int seedDays = SampleData.DefaultDays) =>
        Configure(new DbContextOptionsBuilder<HamDbContext>().UseSqlite(connectionString), seedDays);

    /// <summary>
    /// Otwarte połączenie, np. baza w pamięci: SQLite trzyma dane tylko, dopóki połączenie jest otwarte.
    /// To SQLite ":memory:", a nie provider EF InMemory: ten nie obsługuje typów złożonych.
    /// </summary>
    public static DbContextOptions<HamDbContext> CreateOptions(DbConnection openConnection, int seedDays = SampleData.DefaultDays) =>
        Configure(new DbContextOptionsBuilder<HamDbContext>().UseSqlite(openConnection), seedDays);

    private static DbContextOptions<HamDbContext> Configure(DbContextOptionsBuilder<HamDbContext> builder, int seedDays)
    {
        // seedDays = 0: tylko budynki i pokoje, bez historycznych przelotów (szybkie testy)
        builder.UseSeeding((ctx, _) => SampleData.Seed(ctx, seedDays));
        builder.UseAsyncSeeding((ctx, _, ct) => SampleData.SeedAsync(ctx, seedDays, ct));
        return builder.Options;
    }
}

/// <summary>Używana tylko przez narzędzie "dotnet ef" (migracje).</summary>
public class HamDbContextFactory : IDesignTimeDbContextFactory<HamDbContext>
{
    public HamDbContext CreateDbContext(string[] args) =>
        new(HamDbContext.CreateOptions("Data Source=hygrotherm.db"));
}
