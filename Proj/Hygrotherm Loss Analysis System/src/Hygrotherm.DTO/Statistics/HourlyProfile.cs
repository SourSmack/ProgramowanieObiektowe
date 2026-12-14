namespace Hygrotherm.DTO.Statistics;

/// <summary>Profil dobowy (wynik GroupBy po godzinie).</summary>
public record HourlyProfile(int Hour, double AvgTemperatureC, double AvgHumidity, int Count);
