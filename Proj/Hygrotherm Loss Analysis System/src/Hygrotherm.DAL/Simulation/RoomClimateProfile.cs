namespace Hygrotherm.DAL.Simulation;

/// <summary>
/// Parametry mikroklimatu pokoju używane przez symulację drona.
/// </summary>
/// <param name="BaseTemperatureC">Średnia temperatura pokoju.</param>
/// <param name="BaseHumidity">Średnia wilgotność względna (%).</param>
/// <param name="DailyAmplitudeK">Amplituda dobowa temperatury.</param>
/// <param name="PeakHour">Godzina dobowego maksimum temperatury.</param>
/// <param name="ColdWallDropK">Spadek temperatury przy ścianie Y = 0 (np. nieocieplona ściana północna).</param>
/// <param name="HumidityPeakBoost">Dodatkowa wilgotność w godzinach szczytu (kąpiel, gotowanie).</param>
/// <param name="HumidityPeakHours">Godziny, w których występuje szczyt wilgotności.</param>
public record RoomClimateProfile(
    double BaseTemperatureC,
    double BaseHumidity,
    double DailyAmplitudeK = 1.0,
    int PeakHour = 15,
    double ColdWallDropK = 0.0,
    double HumidityPeakBoost = 0.0,
    int[]? HumidityPeakHours = null)
{
    public static RoomClimateProfile Default { get; } = new(21.0, 45.0);
}
