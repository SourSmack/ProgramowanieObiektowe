# Hygrotherm Loss Analysis System

System do analizy temperatury i wilgotności pomieszczeń na podstawie skanów drona: pomiary mają
współrzędne XYZ w pokoju, a aplikacja liczy statystyki, wykrywa ryzyko pleśni, szacuje straty ciepła
i podpowiada naprawy. Interfejs konsolowy w Spectre.Console.

Projekt (UML) jest w [`docs/uml`](docs/uml/README.md).

## Uruchomienie

Wymagany .NET SDK 10.

```bash
dotnet run --project src/Hygrotherm.UI.ConsoleApp              # start bez bazy
dotnet run --project src/Hygrotherm.UI.ConsoleApp -- db sqlite  # od razu lokalna baza (plik hygrotherm.db)
dotnet run --project src/Hygrotherm.UI.ConsoleApp -- db memory  # baza w pamięci
```

Przy pierwszym `db sqlite` aplikacja stosuje migracje i dodaje dane przykładowe:
3 budynki, 15 pokoi, 2 drony i 14 dni przelotów (około 47 tys. pomiarów, generowane deterministycznie).

### Sterowanie

Aplikację obsługuje się strzałkami. Pod każdym ekranem jest menu dopasowane do tego, co jest wybrane
(menu główne → budynek → pokój):

| Klawisz | Co robi |
|---|---|
| ↑ / ↓ | wybór pozycji |
| → / Enter | otwarcie podmenu (▸) albo wykonanie |
| ← / Esc | poprzednie okno: najpierw zamyka podmenu, potem cofa do poprzedniego ekranu (jak w przeglądarce, razem z wybranym budynkiem/pokojem) |
| Home | menu główne |
| : | wpisanie komendy ręcznie (tabela niżej) |

Po wybraniu opcji menu zostaje w tym samym miejscu (to samo podmenu, ta sama zaznaczona pozycja),
więc można od razu wybrać kolejną, np. następny pokój albo inną analizę. `Home` wraca na początek menu.

Pozycje z „…” (inny plik SQLite, adres zewnętrznej bazy) pytają o tekst; puste pole anuluje.
Gdy wejście nie jest terminalem (np. `< plik.txt`), aplikacja czyta komendy linia po linii.

### Komendy

| Komenda | Co robi |
|---|---|
| `db sqlite [plik]` / `db memory` / `db external <url>` | wybór bazy (lokalna XOR zewnętrzna; zewnętrzna jest jeszcze szkieletem) |
| `ls` | lista budynków |
| `b <id>` / `b <id> r <id>` | budynek z ostatnimi odczytami / od razu pokój |
| `r <id>` | pokój w wybranym budynku: mapa cieplna ostatniego skanu |
| `scan [<id>] [r <id>]` | przelot drona i zapis pomiarów do aktywnej bazy |
| `analyze [<id>] [r <id>] [--stats --extremes --charts --mold --loss --all]` | analiza na żądanie, liczone są tylko wybrane sekcje |
| `hottest` / `coldest` / `driest` / `wettest [n]` | ranking pokoi we wszystkich budynkach |
| `home` / `~` | powrót do menu startowego (czyści wybór budynku, baza zostaje) |
| `back` / `<` | poprzedni ekran z historii (to samo co ← w menu); komunikaty o błędach nie trafiają do historii |
| `help`, `exit` | pomoc, wyjście |

Przykład: `db sqlite`, `b 1`, `r 4`, `analyze --all`.

## Struktura

```
src/
  Hygrotherm.Model           encje (Structure/) i generyczny model przestrzenny (Spatial/)
  Hygrotherm.DTO             obiekty dla UI, raport analizy na żądanie, atrybut [DisplayColumn]
  Hygrotherm.DAL             EF Core: kontekst, konfiguracje, migracje, brokery, dane przykładowe
  Hygrotherm.Logic           Manager, serwisy (LINQ GroupBy), model domenowy, metody rozszerzające
  Hygrotherm.UI.ConsoleApp   kontroler (maszyna stanów), widok Spectre, komendy, refleksja
tests/
  Hygrotherm.Tests           xUnit, baza SQLite w pamięci
```

## Testy i migracje

```bash
dotnet test
dotnet tool restore
dotnet ef migrations add <Nazwa> --project src/Hygrotherm.DAL --startup-project src/Hygrotherm.UI.ConsoleApp
```
