using System.Runtime.CompilerServices;
using Hygrotherm.DTO.Entities;
using Hygrotherm.Simulation;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Jedyne źródło danych na żywo. Na razie przelot jest symulowany (siatka XYZ w obrysie pokoju
/// i model klimatu z anomaliami). Prawdziwy dron podłączy się tutaj, bez zmian w innych warstwach.
/// Dron nie zna bazy: zapis robi DataManager.
/// </summary>
public class DroneBroker(int droneId = 1, int? seed = null) : IBroker
{
    private readonly Random _random = seed is null ? new Random() : new Random(seed.Value);

    public int DroneId { get; } = droneId;
    public DataManager.DataSourceOptions Source => DataManager.DataSourceOptions.Drone;
    public bool IsConnected { get; private set; }

    /// <summary>Dron to urządzenie zewnętrzne; na razie łącze jest symulowane.</summary>
    public Task<bool> ConnectAsync(string? target = null, CancellationToken ct = default) =>
        Task.FromResult(IsConnected = true);

    public async Task<ScanSession> ScanRoomAsync(Room room, double gridStepM, CancellationToken ct = default)
    {
        EnsureConnected();
        var measurements = new List<Measurement>();
        await foreach (var m in StreamAsync(room, gridStepM, ct))
            measurements.Add(m);

        return new ScanSession
        {
            DroneId = DroneId,
            RoomId = room.Id,
            Room = room,
            GridStepM = gridStepM,
            StartedAt = measurements.Count > 0 ? measurements[0].Sample.Timestamp : DateTime.Now,
            FinishedAt = measurements.Count > 0 ? measurements[^1].Sample.Timestamp : DateTime.Now,
            Measurements = measurements
        };
    }

    public async IAsyncEnumerable<Measurement> StreamAsync(Room room, double gridStepM,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        EnsureConnected();
        var profile = RoomProfiles.For(room.Id);
        var time = DateTime.Now;

        foreach (var point in ClimateSimulator.Grid(room.Bounds, gridStepM))
        {
            ct.ThrowIfCancellationRequested();
            yield return new Measurement { Sample = ClimateSimulator.Measure(profile, point, time, _random) };
            time = time.AddSeconds(2);   // dron przelatuje do kolejnego punktu
            await Task.Yield();
        }
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("DroneBroker: brak połączenia z dronem.");
    }

    public void Dispose()
    {
        IsConnected = false;
        GC.SuppressFinalize(this);
    }
}
