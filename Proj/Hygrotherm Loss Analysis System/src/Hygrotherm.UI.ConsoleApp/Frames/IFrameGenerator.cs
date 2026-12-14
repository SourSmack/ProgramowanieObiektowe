using Hygrotherm.DTO.Frames;
using Spectre.Console.Rendering;

namespace Hygrotherm.UI.ConsoleApp.Frames;

public interface IFrameGenerator
{
    IRenderable Generate(FrameKind kind, object? model = null);
}
