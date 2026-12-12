# Hygrotherm Loss Analysis System: projekt UML

Źródła diagramów to pliki `*.puml` w tym folderze (wspólny styl: `Style.iuml`). Wygenerowane obrazki leżą w `images/`.

```bash
cd docs/uml
plantuml -gui                      # podgląd na żywo w aplikacji PlantUML
plantuml -tpng -o images *.puml    # regeneracja obrazków do images/
```

| Diagram | Co pokazuje |
|---|---|
| [FolderStructure](images/FolderStructure.png) | projekty (N-Layer) i foldery: Structure/, Spatial/, Services/, Extensions/, ... |
| [ComponentDiagram](images/ComponentDiagram.png) | warstwy UI → Logic → DAL; dron (live) → DataManager → baza lokalna XOR zewnętrzna |
| [SpatialDomainModel](images/SpatialDomainModel.png) | generyczny model przestrzenny `IRoom<TSample>`, `IBuilding<TRoom>`, `Point3D`, `BoundingBox3D` |
| [EntityModel](images/EntityModel.png) | encje EF (CodeFirst): Building, Room, Drone, ScanSession, Measurement |
| [DatabaseSchema](images/DatabaseSchema.png) | tabele po migracji `InitialCreate` |
| [DataAccessLayer](images/DataAccessLayer.png) | `IDataManager`, `DroneSensorBroker`, `IBuildingDataBroker` (store + fetch), `HygroDbContext`, `SampleData` |
| [BusinessLogic](images/BusinessLogic.png) | `Manager`, serwisy, `AnalysisReport` na żądanie (`[Flags] AnalysisParts`), extension methods |
| [UserInterface](images/UserInterface.png) | `Controller` z publicznym API `IController` (`SupplyInputAsync`, `GetMenuAsync`), `IView` (Spectre, prowadzi pętlę wejścia), menu strzałkowe (`Navigation`), `IFrameGenerator`, komendy odkrywane refleksją, `ReflectionTableRenderer<T>` |
| [MenuNavigation](images/MenuNavigation.png) | menu strzałkowe: `Menu`/`MenuItem`, `MenuNavigator` (↑↓→←, Home, `:`), `MenuBuilder` zależny od kontekstu (menu główne / budynek / pokój) |
| [ControllerStateMachine](images/ControllerStateMachine.png) | pętla główna kontrolera: ReadInput (czeka, aż widok wywoła `SupplyInputAsync`) → Dispatch → Execute → RenderFrame → ReadInput; `home` / `~` wraca do menu, `back` / `<` (← w menu) cofa do poprzedniego ekranu z historii, wyjście tylko przez `exit` |
| [BuildingAnalysisSequence](images/BuildingAnalysisSequence.png) | wybór budynku z menu strzałkami (lekkie DTO), analiza na żądanie, cofnięcie ← do poprzedniego ekranu |
| [DroneScanSequence](images/DroneScanSequence.png) | „Skan drona: ten pokój” z menu (`scan r <id>`): dron mierzy pokój, DataManager zapisuje wynik do aktywnej bazy |

## Decyzje projektowe
- **Dron to jedyne źródło danych na żywo.** Nie ma czujników stałych. Dron nie zna bazy: `DataManager.ScanAndStoreAsync` pobiera
  `ScanSession` z `DroneSensorBroker` i zapisuje ją do aktualnie wybranej bazy.
- **Dwie bazy, aktywna zawsze jedna (XOR):** `EfBuildingDataBroker` (lokalna: SQLite w pliku albo SQLite `:memory:`) albo `ExternalApiBuildingDataBroker`
  (docelowo). Obie implementują `IBuildingDataBroker` z operacjami store i fetch.
- `Room<Args...>` (wariadyczne) → `IRoom<TSample>` + selektor `Func<TSample,double>` / `params HygroMetric[]`.
- Każdy `Measurement` ma własne XYZ i należy do `ScanSession` (jeden przelot drona nad pokojem).
- `JSONFrameGenerator` → `SpectreFrameGenerator` zwracający `IRenderable` (tabele, wykresy, mapa cieplna).
- Ciężkie obliczenia (statystyki, wykresy, pleśń, straty) tylko w `AnalysisReport`, liczone wyłącznie dla zamówionych `AnalysisParts`.

## Checklista wymagań
| Wymaganie | Gdzie |
|---|---|
| Proj 3: LINQ + GroupBy | `StatisticsService` (per pokój / piętro / godzina / dzień, ranking) |
| Proj 3: klasy abstrakcyjne i interfejsy | `EntityBase`, `DataBrokerBase`, `SpatialRoomBase<T>`; `I*` w każdej warstwie |
| Proj 4: metody rozszerzające | `StatisticsExtensions`, `HygroSampleExtensions`, `QueryableMeasurementExtensions`, `MappingExtensions`, `Point3DExtensions`, `SpectreExtensions` |
| Proj 5: warstwy + testy | Model / DTO / DAL / Logic / UI.ConsoleApp / Tests |
| Proj 6: EF CodeFirst + migracje | `HygroDbContext`, `IEntityTypeConfiguration`, `HasData` (drony), `UseSeeding` (budynki, pokoje, pomiary), migracja `InitialCreate` |
| Proj 7: Services + InMemoryDb | serwisy przez DI (`AddHygrothermCore`), baza w pamięci SQLite `:memory:` (komenda `db memory` i testy) |
| Refleksja | `CommandRegistry`, `ReflectionTableRenderer<T>` + `[DisplayColumn]`, `ApplyConfigurationsFromAssembly` |
| Spectre.Console | `ConsoleView`, `SpectreFrameGenerator`, `SpectreExtensions` |
