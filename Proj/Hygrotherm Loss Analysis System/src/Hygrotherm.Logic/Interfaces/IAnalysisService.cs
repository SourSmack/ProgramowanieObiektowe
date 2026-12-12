using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Interfaces;

public interface IAnalysisService
{
    /// <returns>Raport z zamówionymi sekcjami albo null, gdy budynek nie istnieje.</returns>
    Task<AnalysisReport?> AnalyzeAsync(AnalysisRequest request, CancellationToken ct = default);
}
