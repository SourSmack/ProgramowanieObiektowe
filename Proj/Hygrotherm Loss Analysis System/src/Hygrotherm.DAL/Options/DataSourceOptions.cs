namespace Hygrotherm.DAL.Options;

public record DataSourceOptions(DataSourceKind Kind, string ConnectionString)
{
    public const string DefaultSqliteFile = "hygrotherm.db";

    public static DataSourceOptions Sqlite(string file = DefaultSqliteFile) => new(DataSourceKind.LocalSqlite, $"Data Source={file}");
    public static DataSourceOptions InMemory(string name = "hygrotherm") =>
        new(DataSourceKind.InMemory, $"Data Source={name};Mode=Memory;Cache=Shared");
    public static DataSourceOptions External(string url) => new(DataSourceKind.ExternalApi, url);
}
