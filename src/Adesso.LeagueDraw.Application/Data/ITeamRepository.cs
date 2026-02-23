using Adesso.LeagueDraw.Domain.Entities;

namespace Adesso.LeagueDraw.Application.Data;

/// <summary>
/// Provides access to countries and their teams for the draw.
/// </summary>
public interface ITeamRepository
{
    /// <summary>
    /// Gets all countries with their teams (e.g. for seeding or for draw).
    /// </summary>
    Task<IReadOnlyList<Country>> GetCountriesWithTeamsAsync(CancellationToken cancellationToken = default);
}
