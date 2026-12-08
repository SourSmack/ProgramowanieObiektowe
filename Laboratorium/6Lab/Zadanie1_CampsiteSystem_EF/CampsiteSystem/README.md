# Zadanie 1 – CampsiteSystem z EF Core i Code First

Projekt odtworzony na podstawie opisu z „PO_Lab05 – Dodatek 4” i przerobiony według „PO_Lab06 – Dodatek 1”.
Jeśli pracujesz na oryginalnym projekcie z pliku .7z, wystarczy przenieść do niego pliki z tabeli poniżej.

## Pliki zmienione względem wersji z listami w pamięci

| Plik | Zmiana |
|---|---|
| `DAL/DAL.csproj` | pakiety `Microsoft.EntityFrameworkCore`, `.SqlServer`, `.Tools` w wersji 10.0.15 |
| `DAL/AppDbContext.cs` | dziedziczy po `DbContext`; `DbSet<>` zamiast `List<>`; `OnConfiguring` z `UseSqlServer` |
| `DAL/DataSeeder.cs` | **usunięty** (razem z wywołaniami w konstruktorze kontekstu) |
| `Services/Services/CampsiteService.cs` | `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`, `SaveChangesAsync`; bez ręcznego `Max()+1` |
| `Services/Services/CabinService.cs` | jw. + `Include(x => x.Campsite)`; bez ręcznego dopisywania do `campsite.Cabins` |
| `CampsiteSystem.Console/Program.cs` | `AddDbContext` + `AddScoped`, `CreateScope()`, `async Task Main` + `await`, sprawdzanie wyników CRUD |

Model, DTO, mapowania, interfejsy i klasy rozszerzające pozostały bez zmian.

## Uruchomienie (Visual Studio 2026)

1. W `DAL/AppDbContext.cs` zamień `ImieNazwisko` w nazwie bazy na własne imię i nazwisko.
2. Zbuduj rozwiązanie (pakiety NuGet przywrócą się automatycznie).
3. Ustaw **DAL** jako projekt startowy, a w *Package Manager Console* wybierz *Default project*: **DAL**. Wykonaj:
   ```powershell
   Add-Migration Initial -Project DAL -OutputDir Migrations
   Update-Database -Project DAL
   ```
4. Ustaw **CampsiteSystem.Console** jako projekt startowy i uruchom (F5).
5. W *Widok → SQL Server Object Explorer* sprawdź: bazę `CampsiteSystemDb…`, tabele `Campsites`, `Cabins`, `__EFMigrationsHistory`.

Program na końcu usuwa dodany domek i kemping (tak jak w instrukcji), więc po uruchomieniu tabele są puste.
Aby zobaczyć rekordy w bazie, zakomentuj dwa ostatnie bloki „Usunięcie …” w `Program.cs`.
