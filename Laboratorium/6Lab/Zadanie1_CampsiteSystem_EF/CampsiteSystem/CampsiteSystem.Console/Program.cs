using DAL;
using Microsoft.Extensions.DependencyInjection;
using Services.DTO.Cabin;
using Services.DTO.Campsite;
using Services.Interfaces;
using Services.Services;

namespace CampsiteSystem.Console;

internal class Program {
    static async Task Main() {
        //DI: DbContext jako Scoped (AddDbContext), serwisy też Scoped – ten sam czas życia
        using var serviceProvider = new ServiceCollection()
            .AddDbContext<AppDbContext>()
            .AddScoped<ICampsiteService,CampsiteService>()
            .AddScoped<ICabinService,CabinService>()
            .BuildServiceProvider();

        //w aplikacji konsolowej zakres (scope) tworzy się samodzielnie
        using var scope = serviceProvider.CreateScope();
        var campsiteService = scope.ServiceProvider.GetRequiredService<ICampsiteService>();
        var cabinService = scope.ServiceProvider.GetRequiredService<ICabinService>();

        //Dodanie nowego kempingu
        var campsiteId = await campsiteService.CreateAsync(
            new CreateCampsiteDto { Name="Kemping Bieszczady" }
        );
        if(campsiteId==0) {
            System.Console.WriteLine("Nie udało się dodać kempingu."); return;
        }

        //Dodanie domku do nowego kempingu
        var cabinId = await cabinService.CreateAsync(
            new CreateCabinDto {
                Number=1,
                Capacity=5,
                PricePerNight=320,
                CampsiteId=campsiteId
            }
        );
        if(cabinId==0) {
            System.Console.WriteLine("Nie udało się dodać domku."); return;
        }

        //Aktualizacja domku
        var updated = await cabinService.UpdateAsync(
            cabinId,
            new UpdateCabinDto {
                Number=1,
                Capacity=6,
                PricePerNight=350,
                CampsiteId=campsiteId
            }
        );
        if(updated) System.Console.WriteLine("Domek został zaktualizowany.");

        //Pobranie wybranego domku
        var selectedCabin = await cabinService.GetByIdAsync(cabinId);
        if(selectedCabin!=null)
            System.Console.WriteLine(
                $"\n■ Numer domku: {selectedCabin.Number}, "+
                $"pojemność [liczba osób]: {selectedCabin.Capacity}, "+
                $"cena [zł za noc]: {selectedCabin.PricePerNight} zł, "+
                $"kemping: {selectedCabin.CampsiteName}"
            );

        //Wyświetlenie wszystkich kempingów
        var campsites = await campsiteService.GetAllAsync();
        System.Console.WriteLine("\n■ Kempingi:");
        foreach(var campsite in campsites)
            System.Console.WriteLine(
                $"Id kempingu: {campsite.CampsiteId}, "+
                $"nazwa: {campsite.Name}"
            );

        //Wyświetlenie wszystkich domków
        var cabins = await cabinService.GetAllAsync();
        System.Console.WriteLine("\n■ Domki:");
        foreach(var cabin in cabins)
            System.Console.WriteLine(
                $"Id domku: {cabin.CabinId}, "+
                $"numer domku: {cabin.Number}, "+
                $"pojemność [liczba osób]: {cabin.Capacity}, "+
                $"cena [zł za noc]: {cabin.PricePerNight} zł, "+
                $"kemping: {cabin.CampsiteName}"
            );

        //Usunięcie domku
        var cabinDeleted = await cabinService.DeleteAsync(cabinId);
        if(cabinDeleted) System.Console.WriteLine("\nDomek został usunięty.");

        //Usunięcie kempingu
        var campsiteDeleted = await campsiteService.DeleteAsync(campsiteId);
        if(campsiteDeleted) System.Console.WriteLine("Kemping został usunięty.");
    }
}
