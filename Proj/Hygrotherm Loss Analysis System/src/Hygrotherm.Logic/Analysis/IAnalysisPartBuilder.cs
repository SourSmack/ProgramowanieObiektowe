using Hygrotherm.Logic;
using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Analysis;

// Buduje jedną sekcję raportu. AnalysisService uruchamia tylko zamówione części.
public interface IAnalysisPartBuilder
{
    AnalysisRequest.Part Part { get; }
    Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default);
}
