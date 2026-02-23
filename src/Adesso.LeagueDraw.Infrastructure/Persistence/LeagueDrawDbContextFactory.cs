using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Adesso.LeagueDraw.Infrastructure.Persistence;

/// <summary>
/// Used by EF Core tools (e.g. dotnet ef database update, dotnet ef migrations add).
/// </summary>
public sealed class LeagueDrawDbContextFactory : IDesignTimeDbContextFactory<LeagueDrawDbContext>
{
    public LeagueDrawDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Adesso.LeagueDraw.Api");
        if (!Directory.Exists(basePath))
            basePath = Directory.GetCurrentDirectory();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=leaguedraw.db";

        var optionsBuilder = new DbContextOptionsBuilder<LeagueDrawDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new LeagueDrawDbContext(optionsBuilder.Options);
    }
}
