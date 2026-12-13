# Hygrotherm Loss Analysis System: projekt UML

Źródła diagramów to pliki `*.puml` w tym folderze (wspólny styl: `Style.iuml`). Wygenerowane obrazki leżą obok źródeł (`Nazwa.puml` → `Nazwa.png`).

```bash
cd docs/uml
plantuml -gui                      # podgląd na żywo w aplikacji PlantUML
plantuml -tpng *.puml    # regeneracja obrazków obok plików .puml
```

| Diagram | Co pokazuje |
|---|---|
| [FolderStructure](FolderStructure.png) | projekty (N-Layer) i foldery: Core/, Ham3d/ (GeoSpatial/, EnvironmentalMeasurements/); DTO (Entities/, Statistics/, Analysis/, Navigation/, Frames/, Attributes/); DAL: Brokers/, Database/; Logic: Analysis/, Statistics/; Simulation/ w katalogu głównym |
| [ComponentDiagram](ComponentDiagram.png) | warstwy UI → Logic → DAL; dron (live) → DataManager → baza lokalna XOR zewnętrzna |
| [ModelLayers](ModelLayers.png) | łańcuch modelu: Core (generyczne `ISample`, `ISampleSet<T>`, `SampleSetBase<T>`, `IBuilding<T>`) → moduł Ham3d (GeoSpatial, EnvironmentalMeasurements: `HamSample` z zagnieżdżonym structem `HamMetric`; `Ham3dHouse` agreguje `Ham3dRoom`) → encje = DTO w `Hygrotherm.DTO` (`Measurement` zawiera `HamSample`) → baza |
| [EntityModel](EntityModel.png) | encje EF (CodeFirst), które są zarazem DTO: Building, Room, Drone, ScanSession, Measurement (zawiera `HamSample` jako typ złożony) z wyliczonymi właściwościami (ostatni odczyt, podsumowanie skanu); siatka skanu |
| [DatabaseSchema](DatabaseSchema.png) | tabele po migracjach `InitialCreate` i `HamSampleComposition` |
| [DataAccessLayer](DataAccessLayer.png) | `IBroker` z 3 implementacjami (`DroneBroker`, `LocalDbBroker`, `ExternalDbBroker`), `DataManager` agreguje listę brokerów (enum `DataManager.DataSourceOptions`), `HamDbContext`, `SampleData` |
| [BusinessLogic](BusinessLogic.png) | `Manager`, serwisy, `AnalysisReport` na żądanie (`[Flags] AnalysisRequest.Part`), extension methods |
| [UserInterface](UserInterface.png) | `Controller` z publicznym API `IController` (`SupplyInputAsync`, `GetMenuAsync`), `IView` (Spectre, prowadzi pętlę wejścia), menu strzałkowe (`Navigation`), `IFrameGenerator`, komendy odkrywane refleksją, `ReflectionTableRenderer<T>` |
| [MenuNavigation](MenuNavigation.png) | menu strzałkowe: `Menu`/`MenuItem`, `MenuNavigator` (↑↓→←, Home, `:`), `MenuBuilder` zależny od kontekstu (menu główne / budynek / pokój) |
| [ControllerStateMachine](ControllerStateMachine.png) | pętla główna kontrolera: ReadInput (czeka, aż widok wywoła `SupplyInputAsync`) → Dispatch → Execute → RenderFrame → ReadInput; `home` / `~` wraca do menu, `back` / `<` (← w menu) cofa do poprzedniego ekranu z historii, wyjście tylko przez `exit` |
| [BuildingAnalysisSequence](BuildingAnalysisSequence.png) | wybór budynku z menu strzałkami (lekkie DTO), analiza na żądanie, cofnięcie ← do poprzedniego ekranu |
| [StartupSequence](StartupSequence.png) | Uruchomienie aplikacji: rejestracja usług w DI, budowa obiektów, odkrycie komend refleksją, start kontrolera, połączenie z bazą z argumentu `db sqlite` (migracje i seed), pętla widoku |
| [DroneScanSequence](DroneScanSequence.png) | „Skan drona: ten pokój” z menu (`scan r <id>`): dron mierzy pokój, DataManager zapisuje wynik do aktywnej bazy |

## Decyzje projektowe
- **Dron to jedyne źródło danych na żywo.** Nie ma czujników stałych. Dron nie zna bazy: `DataManager.ScanAndStoreAsync` pobiera
  `ScanSession` z `DroneBroker` i zapisuje ją do aktualnie wybranej bazy.
- **Brokerzy:** jeden `IBroker`, trzy implementacje: `DroneBroker`, `LocalDbBroker` (SQLite w pliku albo `:memory:`, sam trzyma `DbContext`)
  i `ExternalDbBroker` (docelowo). Obie bazy dziedziczą po `DbBroker` (wspólne API store + fetch); aktywna jest zawsze jedna (XOR).
  `DataManager` dostaje listę brokerów z DI i wybiera bazę po `DataManager.DataSourceOptions` (bez fabryki).
- **Interfejs tylko tam, gdzie coś daje:** granica warstwy (`IDataManager`, `IManager`), kilka implementacji (`IBroker`, `IAnalysisPartBuilder`)
  albo atrapa w testach (`IView`, `IFrameGenerator`, `IController`). Pary interfejs + jedna klasa zostały usunięte.
- `Room<Args...>` (wariadyczne) → `ISampleSet<TSample>` + selektor `Func<TSample,double>`, np. `room.Highest(s => s.Metric.TemperatureC)`.
- Każdy `Measurement` ma własne XYZ i należy do `ScanSession` (jeden przelot drona nad pokojem).
- `JSONFrameGenerator` → `SpectreFrameGenerator` zwracający `IRenderable` (tabele, wykresy, mapa cieplna).
- Ciężkie obliczenia (statystyki, wykresy, pleśń, straty) tylko w `AnalysisReport`, liczone wyłącznie dla zamówionych `AnalysisRequest.Parts`.
- `Hygrotherm.DTO` (foldery Entities, Statistics, Analysis, Navigation, Frames, Attributes) zawiera dane przekazywane między różnymi klasami. Typ, który opisuje stan jednej klasy, jest w niej zagnieżdżony (np. `DataManager.DataSourceOptions`, `Controller.ControllerState`, `ControllerContext.ScreenSnapshot`, `CommandRegistry.CommandResult`, `HamSample.HamMetric`).
- Encje są DTO (`Hygrotherm.DTO.Entities`): brak osobnych `BuildingDto`/`RoomDto` powielających te same pola; encja sama liczy wartości pochodne (`Room.LastTemperatureC`, `ScanSession.PointCount`).

## Checklista wymagań
| Wymaganie | Gdzie |
|---|---|
| Proj 3: LINQ + GroupBy | `StatisticsService` (per pokój / piętro / godzina / dzień, ranking) |
| Proj 3: klasy abstrakcyjne i interfejsy | `EntityBase`, `DbBroker`, `CommandBase`, `SampleSetBase<T>`; `IBroker`, `IAnalysisPartBuilder`, `IDataManager`, `IManager`, `IView` |
| Proj 4: metody rozszerzające | `StatisticsExtensions`, `QueryableMeasurementExtensions`, `SpectreExtensions` |
| Proj 5: warstwy + testy | Model / DTO / DAL / Logic / UI.ConsoleApp / Tests |
| Proj 6: EF CodeFirst + migracje | `HamDbContext`, `IEntityTypeConfiguration`, `HasData` (drony), `UseSeeding` (budynki, pokoje, pomiary), migracje `InitialCreate`, `HamSampleComposition` (indeks po przejściu na typ złożony) |
| Proj 7: Services + InMemoryDb | serwisy i brokerzy przez DI (`AddHygrothermCore`), baza w pamięci SQLite `:memory:` (komenda `db memory` i testy) |
| Refleksja | `CommandRegistry`, `ReflectionTableRenderer<T>` + `[DisplayColumn]`, `ApplyConfigurationsFromAssembly` |
| Spectre.Console | `ConsoleView`, `SpectreFrameGenerator`, `SpectreExtensions` |
