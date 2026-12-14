using Hygrotherm.DTO.Entities;
using Hygrotherm.DTO.Frames;
using Hygrotherm.UI.ConsoleApp.Commands;

namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>Stan sesji użytkownika współdzielony przez kontroler i komendy.</summary>
public class ControllerContext
{
    public string ReadBuffer { get; set; } = string.Empty;

    public int? SelectedBuildingId { get; set; }
    public int? SelectedRoomId { get; set; }
    public Building? LastBuilding { get; set; }

    /// <summary>Komenda rozpoznana w stanie Dispatch, wykonywana w stanie Execute.</summary>
    public CommandRegistry.Resolved? PendingCommand { get; set; }

    /// <summary>Ramka do wyświetlenia w stanie RenderFrame.</summary>
    public FrameKind PendingFrame { get; private set; } = FrameKind.Default;
    public object? PendingModel { get; private set; }

    /// <summary>Ramka pochodzi z historii (cofnięcie), więc nie dokładamy jej ponownie na stos.</summary>
    public bool PendingFromHistory { get; private set; }

    /// <summary>
    /// Ostatnia wyświetlona ramka z treścią. Przy błędnym poleceniu pokazujemy ją ponownie,
    /// razem z komunikatem błędu, żeby użytkownik nie tracił tego, co oglądał.
    /// </summary>
    public (FrameKind Kind, object? Model) PreviousFrame { get; set; } = (FrameKind.Default, null);

    /// <summary>Ekran, który użytkownik ogląda (albo nad którym wisi komunikat).</summary>
    public ScreenSnapshot CurrentScreen { get; private set; } = ScreenSnapshot.Start;

    /// <summary>Na ekranie jest komunikat (np. "nie znaleziono"), a nie ekran z treścią.</summary>
    public bool ShowingMessage { get; set; }

    private readonly Stack<ScreenSnapshot> _history = new();

    /// <summary>Poprzednie ekrany, od najnowszego.</summary>
    public IReadOnlyCollection<ScreenSnapshot> History => _history;

    public bool CanGoBack => ShowingMessage || _history.Count > 0;

    public void SetFrame(FrameKind kind, object? model = null, bool fromHistory = false)
    {
        PendingFrame = kind;
        PendingModel = model;
        PendingFromHistory = fromHistory;
    }

    /// <summary>Wyświetlono nowy ekran z treścią: bieżący trafia do historii, chyba że to ten sam ekran.</summary>
    public void NavigateTo(FrameKind kind, object? model)
    {
        var next = new ScreenSnapshot(kind, model, SelectedBuildingId, SelectedRoomId, LastBuilding);
        if (!next.IsSameScreenAs(CurrentScreen))
            _history.Push(CurrentScreen);
        CurrentScreen = next;
        ShowingMessage = false;
    }

    /// <summary>
    /// Cofnięcie do poprzedniego okna. Z komunikatu wracamy do ekranu, nad którym się pojawił;
    /// z ekranu do poprzedniego ekranu ze stosu. Przywraca też wybór budynku i pokoju.
    /// </summary>
    public bool TryGoBack(out ScreenSnapshot screen)
    {
        if (!ShowingMessage)
        {
            if (_history.Count == 0)
            {
                screen = CurrentScreen;
                return false;
            }
            CurrentScreen = _history.Pop();
        }

        screen = CurrentScreen;
        ShowingMessage = false;
        SelectedBuildingId = screen.SelectedBuildingId;
        SelectedRoomId = screen.SelectedRoomId;
        LastBuilding = screen.LastBuilding;
        return true;
    }

    /// <summary>Po zmianie bazy stare ekrany dotyczą innych danych.</summary>
    public void ClearHistory()
    {
        _history.Clear();
        CurrentScreen = ScreenSnapshot.Start;
    }

    /// <summary>Powrót do menu: zapomina wybrany budynek i pokój (baza zostaje).</summary>
    public void ClearSelection()
    {
        LastBuilding = null;
        SelectedBuildingId = null;
        SelectedRoomId = null;
    }

    /// <summary>
    /// Zapamiętany ekran do historii cofania: ramka z gotowymi danymi oraz wybór budynku i pokoju,
    /// który obowiązywał, gdy była wyświetlana (po cofnięciu menu znów do niej pasuje).
    /// </summary>
    public sealed record ScreenSnapshot(
        FrameKind Kind,
        object? Model,
        int? SelectedBuildingId,
        int? SelectedRoomId,
        Building? LastBuilding)
    {
        public static readonly ScreenSnapshot Start = new(FrameKind.Default, null, null, null, null);

        /// <summary>Ekrany, które pokazane ponownie z tym samym wyborem są tym samym ekranem (bez duplikatów w historii).</summary>
        private static readonly HashSet<FrameKind> SameWhenSameSelection =
            [FrameKind.Default, FrameKind.Help, FrameKind.BuildingList, FrameKind.Building, FrameKind.Room];

        public bool IsSameScreenAs(ScreenSnapshot other) =>
            Kind == other.Kind && SameWhenSameSelection.Contains(Kind) &&
            SelectedBuildingId == other.SelectedBuildingId && SelectedRoomId == other.SelectedRoomId;
    }

    /// <summary>
    /// Usunięto budynek (roomId = null) albo pokój: ekrany, które go pokazywały, znikają z historii,
    /// żeby "back" nie wracał do nieistniejących danych.
    /// </summary>
    public void ForgetScreens(int buildingId, int? roomId)
    {
        bool Stale(ScreenSnapshot s) => s.SelectedBuildingId == buildingId && (roomId is null || s.SelectedRoomId == roomId);

        var kept = _history.Reverse().Where(s => !Stale(s)).ToList();
        _history.Clear();
        foreach (var screen in kept)
            _history.Push(screen);

        if (Stale(CurrentScreen))
            CurrentScreen = _history.Count > 0 ? _history.Pop() : ScreenSnapshot.Start;
    }

    public void SelectBuilding(Building building)
    {
        LastBuilding = building;
        SelectedBuildingId = building.Id;
        SelectedRoomId = null;
    }
}
