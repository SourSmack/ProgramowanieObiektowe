using System.Runtime.CompilerServices;
using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Options;
using Hygrotherm.DAL.Seed;
using Hygrotherm.DAL.Simulation;
using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Brokers;

/// <summary>
/// Jedyne źródło danych na żywo. Na razie przelot jest symulowany (siatka XYZ w obrysie pokoju
/// i model klimatu z anomaliami). Prawdziwy dron podłączy się tutaj, bez zmian w innych warstwach.
/// Dron nie zna bazy: zapis robi DataManager.
/// </summary>
public class DroneSensorBroker(int droneId = 1, int? seed = null) : DataBrokerBase, ISensorDataBroker
{
    private readonly Random _random = seed is null ? new Random() : new Random(seed.Value);

    public int DroneId { get; } = droneId;

    protected override Task<bool> OnConnectAsync(DataSourceOptions options, CancellationToken ct) => Task.FromResult(true);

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
            GridStepM = gridStepM,
            StartedAt = measurements.Count > 0 ? measurements[0].Timestamp : DateTime.Now,
            FinishedAt = measurements.Count > 0 ? measurements[^1].Timestamp : DateTime.Now,
            Measurements = measurements
        };
    }

    public async IAsyncEnumerable<Measurement> StreamAsync(Room room, double gridStepM,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        EnsureConnected();
        var profile = SampleData.ProfileFor(room.Id);
        var time = DateTime.Now;

        foreach (var point in ClimateSimulator.Grid(room.Bounds, gridStepM))
        {
            ct.ThrowIfCancellationRequested();
            yield return ClimateSimulator.Measure(profile, point, time, _random);
            time = time.AddSeconds(2);   // dron przelatuje do kolejnego punktu
            await Task.Yield();
        }
    }
}
