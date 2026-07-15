using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cronos.Infrastructure.Persistence;

/// <summary>
/// Enables `dotnet ef migrations add` / `dotnet ef database update` to run from the CLI without
/// spinning up the full Api host. The connection string here is only used to generate migration
/// files (schema diffing) — no real database needs to be reachable for `migrations add`.
/// Override with the CRONOS_DESIGN_TIME_CONNECTION env var to point at a real instance for
/// `database update`.
/// </summary>
public class CronosDbContextFactory : IDesignTimeDbContextFactory<CronosDbContext>
{
    public CronosDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("CRONOS_DESIGN_TIME_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=cronos_design;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<CronosDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new CronosDbContext(optionsBuilder.Options);
    }
}
