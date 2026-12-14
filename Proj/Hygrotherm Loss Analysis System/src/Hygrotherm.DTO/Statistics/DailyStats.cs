namespace Hygrotherm.DTO.Statistics;

/// <summary>Trend dzienny (wynik GroupBy po dacie).</summary>
public record DailyStats(DateTime Day, double AvgTemperatureC, double MinTemperatureC, double AvgHumidity, int Count);
