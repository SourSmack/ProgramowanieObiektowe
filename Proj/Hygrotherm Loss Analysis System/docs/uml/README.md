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
| [UserInterface](images/UserInterface.png) | `Controller`, `IView` (Spectre), `IFrameGenerator`, komendy odkrywane refleksją, `ReflectionTableRenderer<T>` |
| [ControllerStateMachine](images/ControllerStateMachine.png) | pętla główna kontrolera: ReadInput → Dispatch → Execute → RenderFrame → ReadInput; wyjście tylko przez `exit` |
| [BuildingAnalysisSequence](images/BuildingAnalysisSequence.png) | wybór budynku (lekkie DTO), potem analiza na żądanie |
| [DroneScanSequence](images/DroneScanSequence.png) | `scan`: dron mierzy pokój, DataManager zapisuje wynik do aktywnej bazy |

## Decyzje projektowe
- **Dron to jedyne źródło danych na żywo.** Nie ma czujników stałych. Dron nie zna bazy: `DataManager.ScanAndStoreAsync` pobiera
  `ScanSession` z `DroneSensorBroker` i zapisuje ją do aktualnie wybranej bazy.
- **Dwie bazy, aktywna zawsze jedna (XOR):** `EfBuildingDataBroker` (lokalna, SQLite / InMemory w testach) albo `ExternalApiBuildingDataBroker`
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
| Proj 6: EF CodeFirst + migracje | `HygroDbContext`, `IEntityTypeConfiguration`, `HasData`, `UseSeeding`, `InitialCreate` |
| Proj 7: Services + InMemoryDb | serwisy przez DI, `UseInMemoryDatabase` w testach |
| Refleksja | `CommandRegistry`, `ReflectionTableRenderer<T>` + `[DisplayColumn]`, `ApplyConfigurationsFromAssembly` |
| Spectre.Console | `ConsoleView`, `SpectreFrameGenerator`, `SpectreExtensions` |
