using Hygrotherm.DTO.Dto;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>
/// Zapamiętany ekran do historii cofania: ramka z gotowymi danymi oraz wybór budynku i pokoju,
/// który obowiązywał, gdy była wyświetlana (po cofnięciu menu znów do niej pasuje).
/// </summary>
public sealed record ScreenSnapshot(
    FrameKind Kind,
    object? Model,
    int? SelectedBuildingId,
    int? SelectedRoomId,
    BuildingDto? LastBuilding)
{
    public static readonly ScreenSnapshot Start = new(FrameKind.Default, null, null, null, null);

    /// <summary>Ekrany, które pokazane ponownie z tym samym wyborem są tym samym ekranem (bez duplikatów w historii).</summary>
    private static readonly HashSet<FrameKind> SameWhenSameSelection =
        [FrameKind.Default, FrameKind.Help, FrameKind.BuildingList, FrameKind.Building, FrameKind.Room];

    public bool IsSameScreenAs(ScreenSnapshot other) =>
        Kind == other.Kind && SameWhenSameSelection.Contains(Kind) &&
        SelectedBuildingId == other.SelectedBuildingId && SelectedRoomId == other.SelectedRoomId;
}
