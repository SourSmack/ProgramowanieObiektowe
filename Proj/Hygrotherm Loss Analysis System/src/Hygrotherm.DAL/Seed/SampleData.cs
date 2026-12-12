using Hygrotherm.DAL.Simulation;
using Hygrotherm.Model.Spatial;
using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;

namespace Hygrotherm.DAL.Seed;

/// <summary>
/// Przykładowe dane (CodeFirst).
/// Drony trafiają do migracji przez HasData. Budynki, pokoje, przeloty i pomiary
/// dodaje UseSeeding (pomiary są generowane deterministycznie, Random(42)).
/// </summary>
public static class SampleData
{
    public const int DefaultDays = 14;
    public const int DefaultSeed = 42;
    public static readonly DateTime StartDate = new(2026, 11, 27, 0, 0, 0);
    public static readonly int[] ScanHours = [7, 13, 21];
    public const double ScanGridStepM = 1.0;

    public static Building[] Buildings { get; } =
    [
        new() { Id = 1, Name = "Dom jednorodzinny Zielona 12", Address = "ul. Zielona 12, Kraków", Location = new GeoLocation(50.0794, 19.9101), Floors = 3, YearBuilt = 1978, HeatedAreaM2 = 142 },
        new() { Id = 2, Name = "Mieszkanie Osiedle Słoneczne 4/12", Address = "os. Słoneczne 4/12, Wrocław", Location = new GeoLocation(51.1180, 17.0390), Floors = 1, YearBuilt = 1986, HeatedAreaM2 = 58 },
        new() { Id = 3, Name = "Biuro Przemysłowa 8", Address = "ul. Przemysłowa 8, Gdańsk", Location = new GeoLocation(54.3720, 18.6380), Floors = 1, YearBuilt = 2012, HeatedAreaM2 = 210 },
    ];

    public static Room[] Rooms { get; } =
    [
        // Dom: piwnica (-1), parter (0), piętro (1)
        new() { Id = 1,  BuildingId = 1, Name = "Piwnica",              Floor = -1, Bounds = BoundingBox3D.FromSize(6, 5, 2.2), TargetTemperatureC = 12 },
        new() { Id = 2,  BuildingId = 1, Name = "Salon",                Floor = 0,  Bounds = BoundingBox3D.FromSize(6, 5, 2.6), TargetTemperatureC = 21 },
        new() { Id = 3,  BuildingId = 1, Name = "Kuchnia",              Floor = 0,  Bounds = BoundingBox3D.FromSize(4, 3, 2.6), TargetTemperatureC = 20 },
        new() { Id = 4,  BuildingId = 1, Name = "Sypialnia północna",   Floor = 1,  Bounds = BoundingBox3D.FromSize(4, 4, 2.5), TargetTemperatureC = 19 },
        new() { Id = 5,  BuildingId = 1, Name = "Pokój dziecięcy",      Floor = 1,  Bounds = BoundingBox3D.FromSize(4, 3, 2.5), TargetTemperatureC = 21 },
        new() { Id = 6,  BuildingId = 1, Name = "Łazienka",             Floor = 1,  Bounds = BoundingBox3D.FromSize(3, 2, 2.5), TargetTemperatureC = 23 },
        // Mieszkanie w bloku
        new() { Id = 7,  BuildingId = 2, Name = "Pokój dzienny",        Floor = 3,  Bounds = BoundingBox3D.FromSize(5, 4, 2.5), TargetTemperatureC = 21 },
        new() { Id = 8,  BuildingId = 2, Name = "Sypialnia",            Floor = 3,  Bounds = BoundingBox3D.FromSize(4, 3, 2.5), TargetTemperatureC = 19 },
        new() { Id = 9,  BuildingId = 2, Name = "Kuchnia",              Floor = 3,  Bounds = BoundingBox3D.FromSize(3, 3, 2.5), TargetTemperatureC = 20 },
        new() { Id = 10, BuildingId = 2, Name = "Łazienka bez okna",    Floor = 3,  Bounds = BoundingBox3D.FromSize(2, 2, 2.5), TargetTemperatureC = 23 },
        new() { Id = 11, BuildingId = 2, Name = "Przedpokój",           Floor = 3,  Bounds = BoundingBox3D.FromSize(4, 2, 2.5), TargetTemperatureC = 20 },
        // Biuro
        new() { Id = 12, BuildingId = 3, Name = "Open space",           Floor = 0,  Bounds = BoundingBox3D.FromSize(12, 8, 3.0), TargetTemperatureC = 22 },
        new() { Id = 13, BuildingId = 3, Name = "Sala konferencyjna",   Floor = 0,  Bounds = BoundingBox3D.FromSize(6, 4, 3.0), TargetTemperatureC = 21 },
        new() { Id = 14, BuildingId = 3, Name = "Serwerownia",          Floor = 0,  Bounds = BoundingBox3D.FromSize(3, 3, 3.0), TargetTemperatureC = 20 },
        new() { Id = 15, BuildingId = 3, Name = "Kuchnia biurowa",      Floor = 0,  Bounds = BoundingBox3D.FromSize(4, 3, 3.0), TargetTemperatureC = 21 },
    ];

    public static Drone[] Drones { get; } =
    [
        new() { Id = 1, SerialNumber = "HX-0001", Model = "HygroScout S2" },
        new() { Id = 2, SerialNumber = "HX-0002", Model = "HygroScout S2" },
    ];

    /// <summary>Mikroklimat pokoi przykładowych: tu siedzą anomalie, które analiza ma wykryć.</summary>
    private static readonly Dictionary<int, RoomClimateProfile> Profiles = new()
    {
        [1]  = new(11.5, 74, DailyAmplitudeK: 0.3, ColdWallDropK: 1.5),                                 // piwnica: zimno i wilgotno
        [2]  = new(21.3, 44, DailyAmplitudeK: 1.2),
        [3]  = new(20.8, 50, HumidityPeakBoost: 18, HumidityPeakHours: [7, 13, 18, 19]),                  // gotowanie
        [4]  = new(18.2, 58, ColdWallDropK: 4.5),                                                         // nieocieplona ściana północna
        [5]  = new(21.0, 46),
        [6]  = new(22.5, 63, HumidityPeakBoost: 25, HumidityPeakHours: [7, 21]),                         // kąpiele
        [7]  = new(21.8, 41, DailyAmplitudeK: 1.5),
        [8]  = new(19.5, 49, ColdWallDropK: 1.2),
        [9]  = new(21.0, 52, HumidityPeakBoost: 15, HumidityPeakHours: [7, 18, 19]),
        [10] = new(23.0, 72, HumidityPeakBoost: 20, HumidityPeakHours: [7, 21], ColdWallDropK: 2.0),     // brak wentylacji
        [11] = new(19.8, 45, ColdWallDropK: 0.8),
        [12] = new(23.4, 36, DailyAmplitudeK: 2.2, PeakHour: 14),                                         // przegrzewanie po południu
        [13] = new(21.5, 40, DailyAmplitudeK: 1.8, PeakHour: 13),
        [14] = new(26.5, 30, DailyAmplitudeK: 0.5),                                                       // serwery grzeją
        [15] = new(21.2, 47, HumidityPeakBoost: 12, HumidityPeakHours: [13]),
    };

    public static RoomClimateProfile ProfileFor(int roomId) =>
        Profiles.TryGetValue(roomId, out var profile) ? profile : RoomClimateProfile.Default;

    /// <summary>
    /// Wywoływane z OnModelCreating: dane, które trafiają do migracji (HasData).
    /// Budynki i pokoje mają typy złożone (GeoLocation, BoundingBox3D), których EF Core
    /// nie obsługuje w HasData (efcore#31254), dlatego dodaje je <see cref="Seed"/>.
    /// </summary>
    public static void ApplyHasData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drone>().HasData(Drones.Select(d => new Drone
        {
            Id = d.Id, SerialNumber = d.SerialNumber, Model = d.Model
        }));
    }

    /// <summary>Świeże kopie budynków z pokojami: szablonów nie podpinamy do żadnego DbContext.</summary>
    public static List<Building> CreateBuildings() => Buildings.Select(b => new Building
    {
        Id = b.Id, Name = b.Name, Address = b.Address, Location = b.Location,
        Floors = b.Floors, YearBuilt = b.YearBuilt, HeatedAreaM2 = b.HeatedAreaM2,
        Rooms = Rooms.Where(r => r.BuildingId == b.Id).Select(r => new Room
        {
            Id = r.Id, BuildingId = r.BuildingId, Name = r.Name, Floor = r.Floor,
            Bounds = r.Bounds, TargetTemperatureC = r.TargetTemperatureC
        }).ToList()
    }).ToList();

    /// <summary>Deterministyczne przeloty drona: każdy pokój, codziennie o godzinach <see cref="ScanHours"/>.</summary>
    public static IEnumerable<ScanSession> GenerateScans(int days = DefaultDays, int seed = DefaultSeed)
    {
        var random = new Random(seed);

        for (var day = 0; day < days; day++)
        foreach (var hour in ScanHours)
        foreach (var room in Rooms)
        {
            var droneId = Drones[(room.Id + day) % Drones.Length].Id;
            var time = StartDate.AddDays(day).AddHours(hour);
            var profile = ProfileFor(room.Id);

            var measurements = new List<Measurement>();
            foreach (var point in ClimateSimulator.Grid(room.Bounds, ScanGridStepM))
            {
                measurements.Add(ClimateSimulator.Measure(profile, point, time, random));
                time = time.AddSeconds(2);
            }

            yield return new ScanSession
            {
                DroneId = droneId,
                RoomId = room.Id,
                GridStepM = ScanGridStepM,
                StartedAt = measurements[0].Timestamp,
                FinishedAt = measurements[^1].Timestamp,
                Measurements = measurements
            };
        }
    }

    /// <summary>Podpinane przez UseSeeding / UseAsyncSeeding (EF Core 9+).</summary>
    public static async Task SeedAsync(DbContext context, int days, CancellationToken ct = default)
    {
        if (!await context.Set<Building>().AnyAsync(ct))
        {
            context.Set<Building>().AddRange(CreateBuildings());
            await context.SaveChangesAsync(ct);
        }

        if (days > 0 && !await context.Set<ScanSession>().AnyAsync(ct))
        {
            context.Set<ScanSession>().AddRange(GenerateScans(days));
            await context.SaveChangesAsync(ct);
        }

        context.ChangeTracker.Clear();
    }

    public static void Seed(DbContext context, int days)
    {
        if (!context.Set<Building>().Any())
        {
            context.Set<Building>().AddRange(CreateBuildings());
            context.SaveChanges();
        }

        if (days > 0 && !context.Set<ScanSession>().Any())
        {
            context.Set<ScanSession>().AddRange(GenerateScans(days));
            context.SaveChanges();
        }

        context.ChangeTracker.Clear();
    }
}
