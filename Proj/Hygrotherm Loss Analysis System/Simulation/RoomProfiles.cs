namespace Hygrotherm.Simulation;

/// <summary>Mikroklimat pokoi przykładowych: tu siedzą anomalie, które analiza ma wykryć.</summary>
public static class RoomProfiles
{
    /// <summary>Parametry mikroklimatu pokoju używane przez symulację drona.</summary>
    /// <param name="BaseTemperatureC">Średnia temperatura pokoju.</param>
    /// <param name="BaseHumidity">Średnia wilgotność względna (%).</param>
    /// <param name="DailyAmplitudeK">Amplituda dobowa temperatury.</param>
    /// <param name="PeakHour">Godzina dobowego maksimum temperatury.</param>
    /// <param name="ColdWallDropK">Spadek temperatury przy ścianie Y = 0 (np. nieocieplona ściana północna).</param>
    /// <param name="HumidityPeakBoost">Dodatkowa wilgotność w godzinach szczytu (kąpiel, gotowanie).</param>
    /// <param name="HumidityPeakHours">Godziny, w których występuje szczyt wilgotności.</param>
    public record Profile(
        double BaseTemperatureC,
        double BaseHumidity,
        double DailyAmplitudeK = 1.0,
        int PeakHour = 15,
        double ColdWallDropK = 0.0,
        double HumidityPeakBoost = 0.0,
        int[]? HumidityPeakHours = null)
    {
        public static Profile Default { get; } = new(21.0, 45.0);
    }

    private static readonly Dictionary<int, Profile> Profiles = new()
    {
        [1]  = new(11.5, 74, DailyAmplitudeK: 0.3, ColdWallDropK: 1.5),                                 // piwnica: zimno i wilgotno
        [2]  = new(21.3, 44, DailyAmplitudeK: 1.2),
        [3]  = new(20.8, 50, HumidityPeakBoost: 18, HumidityPeakHours: [7, 13, 18, 19]),                  // gotowanie
        [4]  = new(18.2, 58, ColdWallDropK: 4.5),                                                         // nieocieplona ściana północna
        [5]  = new(21.0, 46),
        [6]  = new(22.5, 63, HumidityPeakBoost: 25, HumidityPeakHours: [7, 21]),                         // kąpiele
        [7]  = new(21.8, 41, DailyAmplitudeK: 1.5),
        [8]  = new(19.5, 49, ColdWallDropK: 1.2),
        [9]  = new(21.0, 52, HumidityPeakBoost: 15, HumidityPeakHours: [7, 18, 19]),
        [10] = new(23.0, 72, HumidityPeakBoost: 20, HumidityPeakHours: [7, 21], ColdWallDropK: 2.0),     // brak wentylacji
        [11] = new(19.8, 45, ColdWallDropK: 0.8),
        [12] = new(23.4, 36, DailyAmplitudeK: 2.2, PeakHour: 14),                                         // przegrzewanie po południu
        [13] = new(21.5, 40, DailyAmplitudeK: 1.8, PeakHour: 13),
        [14] = new(26.5, 30, DailyAmplitudeK: 0.5),                                                       // serwery grzeją
        [15] = new(21.2, 47, HumidityPeakBoost: 12, HumidityPeakHours: [13]),
    };

    public static Profile For(int roomId) => Profiles.TryGetValue(roomId, out var profile) ? profile : Profile.Default;
}
