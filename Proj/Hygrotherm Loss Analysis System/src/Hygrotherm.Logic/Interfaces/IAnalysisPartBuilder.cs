using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Services;

namespace Hygrotherm.Logic.Interfaces;

/// <summary>Buduje jedną sekcję raportu. AnalysisService uruchamia tylko zamówione części.</summary>
public interface IAnalysisPartBuilder
{
    AnalysisParts Part { get; }
    Task BuildAsync(AnalysisContext context, AnalysisReport report, CancellationToken ct = default);
}
