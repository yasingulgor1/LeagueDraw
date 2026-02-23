using Adesso.LeagueDraw.Application.Data;
using Adesso.LeagueDraw.Domain.Entities;
using Adesso.LeagueDraw.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Adesso.LeagueDraw.Infrastructure.Data;

public sealed class TeamRepository : ITeamRepository
{
    private readonly LeagueDrawDbContext _db;

    public TeamRepository(LeagueDrawDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Country>> GetCountriesWithTeamsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Countries
            .Include(c => c.Teams)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
