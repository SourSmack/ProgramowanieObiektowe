# Zadanie 2 – Biuro podróży z EF Core i Code First

## Co się zmieniło względem poprzedniej wersji

**Struktura** – kod podzielony na 4 projekty zgodnie z przestrzeniami nazw z poprzedniej wersji:
`TravelAgency.Model` ← `TravelAgency.DAL` ← `TravelAgency.BLL` ← `TravelAgency.UI`.
(Jeśli wolisz jeden projekt konsolowy, możesz wkleić pliki do niego – wtedy pakiety EF i DI instalujesz w tym projekcie.)

**DAL (`TravelDbContext`)**
- Pakiety EF Core 10.0.15 (`Microsoft.EntityFrameworkCore`, `.SqlServer`, `.Tools`) w projekcie DAL.
- Konfiguracja relacji bez zmian (Office→Trip: Cascade, TourGuide→Trip: Restrict, dwie relacje N:M);
  dodane czytelne nazwy tabel łączących: `TripCustomers`, `TripAttractions`.
- Nazwa bazy z własnymi danymi + `TrustServerCertificate=True`.

**Code First zamiast `EnsureCreated()`**
- Usunięte `context.Database.EnsureCreated()` z `Main`. Strukturę bazy tworzą teraz migracje
  (`Add-Migration`, `Update-Database`). `EnsureCreated()` omija migracje (nie tworzy `__EFMigrationsHistory`),
  więc nie należy go łączyć z `Update-Database`.

**BLL (serwisy)**
- Wszystkie metody asynchroniczne: `ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `AnyAsync`, `SaveChangesAsync`.
- `AsNoTracking()` przy odczytach list, `AsSplitQuery()` przy pobieraniu wycieczek z dwiema kolekcjami.
- `Create…Async` zwraca ID nadane przez bazę (EF uzupełnia je po zapisie).
- Usunięte zbędne `Update()` w aktualizacji biura (encja jest śledzona – Change Tracking).
- Usunięcie przewodnika przypisanego do wycieczek blokowane czytelnym komunikatem (relacja Restrict).
- `Assign…Async` zwraca `bool` – UI informuje, gdy klient/atrakcja była już przypisana (wcześniej duplikat był cicho ignorowany).

**UI**
- Kontener DI (`Microsoft.Extensions.DependencyInjection` 11.0.0): `AddDbContext<TravelDbContext>()` + `AddScoped<…>()`.
- `static async Task Main` i `await` zamiast wywołań synchronicznych.
- Każda operacja z menu działa we własnym `scope` (świeży `DbContext` na operację).

## Uruchomienie (Visual Studio 2026)

1. W `TravelAgency.DAL/TravelDbContext.cs` zamień `ImieNazwisko` w nazwie bazy na własne imię i nazwisko.
2. Jeśli zostawiasz starą nazwę bazy, którą wcześniej utworzyło `EnsureCreated()`, najpierw ją usuń
   (`Drop-Database -Project TravelAgency.DAL` albo w SQL Server Object Explorer) – inaczej `Update-Database`
   zgłosi, że tabele już istnieją.
3. Ustaw **TravelAgency.DAL** jako projekt startowy, a w *Package Manager Console* wybierz *Default project*: **TravelAgency.DAL**:
   ```powershell
   Add-Migration Initial -Project TravelAgency.DAL -OutputDir Migrations
   Update-Database -Project TravelAgency.DAL
   ```
4. Ustaw **TravelAgency.UI** jako projekt startowy i uruchom (F5).
5. W SQL Server Object Explorer powinny być tabele: `Offices`, `TourGuides`, `Customers`, `Attractions`, `Trips`,
   `TripCustomers`, `TripAttractions`, `__EFMigrationsHistory`.

Przy kolejnej zmianie modelu: nie edytuj bazy ręcznie – dodaj nową migrację (`Add-Migration NazwaZmiany`) i wykonaj `Update-Database`.
