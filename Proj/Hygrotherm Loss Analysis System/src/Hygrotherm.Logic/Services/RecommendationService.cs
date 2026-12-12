using Hygrotherm.DTO.Analysis;
using Hygrotherm.Logic.Interfaces;

namespace Hygrotherm.Logic.Services;

/// <summary>Sugestie napraw na podstawie sekcji, które zostały policzone.</summary>
public class RecommendationService : IRecommendationService
{
    public IReadOnlyList<string> Suggest(AnalysisReport report)
    {
        var tips = new List<string>();

        foreach (var room in report.MoldRisk?.RiskyRooms ?? [])
            tips.Add($"{room.RoomName}: wilgotność do {room.MaxHumidity:F0}%, ryzyko pleśni. Popraw wentylację lub użyj osuszacza.");

        foreach (var room in report.Losses?.PerRoom ?? [])
        {
            if (room.SpreadK > 3.0)
                tips.Add($"{room.RoomName}: rozrzut temperatur {room.SpreadK:F1} K. Sprawdź izolację ściany (mostek termiczny).");
            if (room.DeficitK > 1.0)
                tips.Add($"{room.RoomName}: niedogrzanie o {room.DeficitK:F1} K. Sprawdź grzejnik i termostat.");
        }

        if (report.Extremes is { } extremes && extremes.Hottest.TemperatureC > 26)
            tips.Add($"{extremes.Hottest.RoomName}: przegrzewanie ({extremes.Hottest.TemperatureC:F1} °C). Ogranicz ogrzewanie lub popraw chłodzenie.");

        if (tips.Count == 0)
            tips.Add("Brak istotnych problemów w zamówionych sekcjach raportu.");

        return tips;
    }
}
