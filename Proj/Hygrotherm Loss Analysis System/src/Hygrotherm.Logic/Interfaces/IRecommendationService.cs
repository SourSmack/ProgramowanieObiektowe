using Hygrotherm.DTO.Analysis;

namespace Hygrotherm.Logic.Interfaces;

public interface IRecommendationService
{
    IReadOnlyList<string> Suggest(AnalysisReport report);
}
