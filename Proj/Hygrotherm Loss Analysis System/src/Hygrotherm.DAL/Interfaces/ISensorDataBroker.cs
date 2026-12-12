using Hygrotherm.Model.Structure;

namespace Hygrotherm.DAL.Interfaces;

/// <summary>Źródło danych na żywo. W systemie jest nim wyłącznie dron.</summary>
public interface ISensorDataBroker : IDataBroker
{
    int DroneId { get; }
    Task<ScanSession> ScanRoomAsync(Room room, double gridStepM, CancellationToken ct = default);
    IAsyncEnumerable<Measurement> StreamAsync(Room room, double gridStepM, CancellationToken ct = default);
}
