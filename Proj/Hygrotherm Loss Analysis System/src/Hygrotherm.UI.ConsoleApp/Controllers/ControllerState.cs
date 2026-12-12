namespace Hygrotherm.UI.ConsoleApp.Controllers;

/// <summary>Stany z diagramu ControllerStateMachine.</summary>
public enum ControllerState
{
    Default,
    ReadInput,
    Dispatch,
    Execute,
    RenderFrame,
    Exiting
}
