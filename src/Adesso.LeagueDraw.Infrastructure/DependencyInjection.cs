using Adesso.LeagueDraw.Application.Data;
using Adesso.LeagueDraw.Application.Draw;
using Adesso.LeagueDraw.Domain.Entities;
using Adesso.LeagueDraw.Infrastructure.Data;
using Adesso.LeagueDraw.Infrastructure.Draw;
using Adesso.LeagueDraw.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Adesso.LeagueDraw.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=leaguedraw.db";

        services.AddDbContext<LeagueDrawDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IDrawResultRepository, DrawResultRepository>();

        return services;
    }

    public static async Task EnsureDatabaseAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LeagueDrawDbContext>();

        var creator = db.GetService<IRelationalDatabaseCreator>();

        if (!await creator.ExistsAsync(cancellationToken).ConfigureAwait(false))
            await creator.CreateAsync(cancellationToken).ConfigureAwait(false);

        if (!await creator.HasTablesAsync(cancellationToken).ConfigureAwait(false))
            await creator.CreateTablesAsync(cancellationToken).ConfigureAwait(false);

        if (!await db.Countries.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            SeedInitialData(db);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static void SeedInitialData(LeagueDrawDbContext db)
    {
        var countryData = new (string Name, string[] Cities)[]
        {
            ("Türkiye", ["İstanbul", "Ankara", "İzmir", "Antalya"]),
            ("Almanya", ["Berlin", "Frankfurt", "Münih", "Dortmund"]),
            ("Fransa", ["Paris", "Marsilya", "Nice", "Lyon"]),
            ("Hollanda", ["Amsterdam", "Rotterdam", "Lahey", "Eindhoven"]),
            ("Portekiz", ["Lisbon", "Porto", "Braga", "Coimbra"]),
            ("İtalya", ["Roma", "Milano", "Venedik", "Napoli"]),
            ("İspanya", ["Sevilla", "Madrid", "Barselona", "Granada"]),
            ("Belçika", ["Brüksel", "Brugge", "Gent", "Anvers"])
        };

        foreach (var (name, cities) in countryData)
        {
            var country = new Country { Name = name };
            foreach (var city in cities)
                country.Teams.Add(new Team { Name = $"Adesso {city}" });
            db.Countries.Add(country);
        }
    }
}
