using System.Text;
using Hygrotherm.Logic;
using Hygrotherm.UI.ConsoleApp;
using Hygrotherm.UI.ConsoleApp.Controllers;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = Encoding.UTF8;

await using var provider = new ServiceCollection()
    .AddHygrothermCore()
    .AddHygrothermConsoleUi()
    .BuildServiceProvider();

// argumenty wywołania są wykonywane jak pierwsza komenda, np. "dotnet run -- db sqlite"
var startup = args.Length > 0 ? new[] { string.Join(' ', args) } : [];
await provider.GetRequiredService<Controller>().RunAsync(startup);
