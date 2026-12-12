using Hygrotherm.DTO.Dto;
using Hygrotherm.UI.ConsoleApp.Commands;
using Hygrotherm.UI.ConsoleApp.Frames;

namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>Stan sesji użytkownika współdzielony przez kontroler i komendy.</summary>
public class ControllerContext
{
    public string ReadBuffer { get; set; } = string.Empty;

    public int? SelectedBuildingId { get; set; }
    public int? SelectedRoomId { get; set; }
    public BuildingDto? LastBuilding { get; set; }

    /// <summary>Komenda rozpoznana w stanie Dispatch, wykonywana w stanie Execute.</summary>
    public ResolvedCommand? PendingCommand { get; set; }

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

    public void SelectBuilding(BuildingDto building)
    {
        LastBuilding = building;
        SelectedBuildingId = building.Id;
        SelectedRoomId = null;
    }
}
