using Hygrotherm.DAL.Options;
using Microsoft.EntityFrameworkCore.Design;

namespace Hygrotherm.DAL.Context;

/// <summary>Używana tylko przez narzędzie "dotnet ef" (migracje).</summary>
public class HygroDbContextFactory : IDesignTimeDbContextFactory<HygroDbContext>
{
    public HygroDbContext CreateDbContext(string[] args) =>
        new(HygroDbContext.CreateOptions(DataSourceOptions.Sqlite()));
}
