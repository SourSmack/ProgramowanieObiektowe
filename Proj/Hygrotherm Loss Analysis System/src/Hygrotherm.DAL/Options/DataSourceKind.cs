namespace Hygrotherm.DAL.Options;

public enum DataSourceKind
{
    /// <summary>Lokalna, plikowa baza SQLite (z migracjami).</summary>
    LocalSqlite,
    /// <summary>Baza w pamięci: SQLite w trybie :memory: (testy, szybkie demo).</summary>
    InMemory,
    /// <summary>Docelowa zewnętrzna baza (na razie niezaimplementowana).</summary>
    ExternalApi
}
