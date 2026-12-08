using Microsoft.Extensions.DependencyInjection;
using TravelAgency.BLL.Interfaces;
using TravelAgency.BLL.Services;
using TravelAgency.DAL;

namespace TravelAgency.UI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Konfiguracja DI. DbContext rejestrujemy przez AddDbContext (czas życia Scoped),
            // a korzystające z niego serwisy również jako Scoped.
            // Bazy NIE tworzymy już przez EnsureCreated() – strukturę bazy tworzą migracje
            // (Add-Migration Initial, Update-Database).
            using var serviceProvider = new ServiceCollection()
                .AddDbContext<TravelDbContext>()
                .AddScoped<IOfficeService, OfficeService>()
                .AddScoped<ITourGuideService, TourGuideService>()
                .AddScoped<ICustomerService, CustomerService>()
                .AddScoped<IAttractionService, AttractionService>()
                .AddScoped<ITripService, TripService>()
                .BuildServiceProvider();

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== SYSTEM ZARZĄDZANIA BIUREM PODRÓŻY ===");
                Console.WriteLine("1. Dodaj biuro podróży");
                Console.WriteLine("2. Dodaj przewodnika");
                Console.WriteLine("3. Dodaj klienta");
                Console.WriteLine("4. Dodaj atrakcję turystyczną");
                Console.WriteLine("5. Utwórz wycieczkę");
                Console.WriteLine("6. Przypisz klienta do wycieczki");
                Console.WriteLine("7. Przypisz atrakcję do wycieczki");
                Console.WriteLine("8. Wyświetl wszystkie wycieczki");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz opcję: ");

                string? choice = Console.ReadLine();

                // Każda operacja z menu działa we własnym zakresie (scope), czyli z nowym DbContextem
                // – jak jedno żądanie w aplikacji webowej. Po błędzie zapisu w kontekście nie zostają
                // "wiszące" encje, a zakres zwalnia kontekst po zakończeniu operacji.
                using var scope = serviceProvider.CreateScope();
                var officeService = scope.ServiceProvider.GetRequiredService<IOfficeService>();
                var guideService = scope.ServiceProvider.GetRequiredService<ITourGuideService>();
                var customerService = scope.ServiceProvider.GetRequiredService<ICustomerService>();
                var attractionService = scope.ServiceProvider.GetRequiredService<IAttractionService>();
                var tripService = scope.ServiceProvider.GetRequiredService<ITripService>();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Nazwa biura: ");
                            int officeIdNew = await officeService.CreateOfficeAsync(Console.ReadLine() ?? string.Empty);
                            Console.WriteLine($"Dodano biuro (ID: {officeIdNew}).");
                            break;

                        case "2":
                            Console.Write("Imię przewodnika: ");
                            string gFirst = Console.ReadLine() ?? string.Empty;
                            Console.Write("Nazwisko przewodnika: ");
                            string gLast = Console.ReadLine() ?? string.Empty;
                            int guideIdNew = await guideService.CreateTourGuideAsync(gFirst, gLast);
                            Console.WriteLine($"Dodano przewodnika (ID: {guideIdNew}).");
                            break;

                        case "3":
                            Console.Write("Imię klienta: ");
                            string cFirst = Console.ReadLine() ?? string.Empty;
                            Console.Write("Nazwisko klienta: ");
                            string cLast = Console.ReadLine() ?? string.Empty;
                            int customerIdNew = await customerService.CreateCustomerAsync(cFirst, cLast);
                            Console.WriteLine($"Dodano klienta (ID: {customerIdNew}).");
                            break;

                        case "4":
                            Console.Write("Nazwa atrakcji: ");
                            int attractionIdNew = await attractionService.CreateAttractionAsync(Console.ReadLine() ?? string.Empty);
                            Console.WriteLine($"Dodano atrakcję (ID: {attractionIdNew}).");
                            break;

                        case "5":
                            foreach (var o in await officeService.GetAllOfficesAsync())
                                Console.WriteLine($"[Biuro ID: {o.OfficeId}] {o.Name}");
                            Console.Write("Podaj ID biura: ");
                            int officeId = int.Parse(Console.ReadLine() ?? "0");

                            foreach (var g in await guideService.GetAllTourGuidesAsync())
                                Console.WriteLine($"[Przewodnik ID: {g.TourGuideId}] {g.FirstName} {g.LastName}");
                            Console.Write("Podaj ID przewodnika: ");
                            int guideId = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Nazwa wycieczki: ");
                            string tripName = Console.ReadLine() ?? string.Empty;

                            int tripIdNew = await tripService.CreateTripAsync(tripName, officeId, guideId);
                            Console.WriteLine($"Utworzono wycieczkę (ID: {tripIdNew}).");
                            break;

                        case "6":
                            foreach (var t in await tripService.GetAllTripsAsync())
                                Console.WriteLine($"[Wycieczka ID: {t.TripId}] {t.Name}");
                            Console.Write("Podaj ID wycieczki: ");
                            int tIdCust = int.Parse(Console.ReadLine() ?? "0");

                            foreach (var c in await customerService.GetAllCustomersAsync())
                                Console.WriteLine($"[Klient ID: {c.CustomerId}] {c.FirstName} {c.LastName}");
                            Console.Write("Podaj ID klienta: ");
                            int custId = int.Parse(Console.ReadLine() ?? "0");

                            bool customerAssigned = await tripService.AssignCustomerToTripAsync(tIdCust, custId);
                            Console.WriteLine(customerAssigned
                                ? "Przypisano klienta do wycieczki."
                                : "Ten klient jest już zapisany na tę wycieczkę.");
                            break;

                        case "7":
                            foreach (var t in await tripService.GetAllTripsAsync())
                                Console.WriteLine($"[Wycieczka ID: {t.TripId}] {t.Name}");
                            Console.Write("Podaj ID wycieczki: ");
                            int tIdAttr = int.Parse(Console.ReadLine() ?? "0");

                            foreach (var a in await attractionService.GetAllAttractionsAsync())
                                Console.WriteLine($"[Atrakcja ID: {a.AttractionId}] {a.Name}");
                            Console.Write("Podaj ID atrakcji: ");
                            int attrId = int.Parse(Console.ReadLine() ?? "0");

                            bool attractionAssigned = await tripService.AssignAttractionToTripAsync(tIdAttr, attrId);
                            Console.WriteLine(attractionAssigned
                                ? "Przypisano atrakcję do wycieczki."
                                : "Ta atrakcja jest już przypisana do tej wycieczki.");
                            break;

                        case "8":
                            var trips = await tripService.GetAllTripsAsync();
                            if (trips.Count == 0)
                                Console.WriteLine("Brak wycieczek w bazie.");
                            foreach (var t in trips)
                            {
                                Console.WriteLine($"\nWycieczka [{t.TripId}]: {t.Name}");
                                Console.WriteLine($"  Biuro: {t.Office?.Name}");
                                Console.WriteLine($"  Przewodnik: {t.TourGuide?.FirstName} {t.TourGuide?.LastName}");
                                Console.WriteLine($"  Atrakcje: {string.Join(", ", t.Attractions.Select(a => a.Name))}");
                                Console.WriteLine($"  Uczestnicy: {string.Join(", ", t.Customers.Select(c => $"{c.FirstName} {c.LastName}"))}");
                            }
                            break;

                        case "0":
                        case null: // koniec strumienia wejścia (np. Ctrl+Z)
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Nieznana opcja.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd: {ex.Message}");
                }
            }
        }
    }
}
