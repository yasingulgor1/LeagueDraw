using Adesso.LeagueDraw.Application.Draw;
using Adesso.LeagueDraw.Domain.Entities;
using Adesso.LeagueDraw.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Adesso.LeagueDraw.Infrastructure.Draw;

public sealed class DrawResultRepository : IDrawResultRepository
{
    private readonly LeagueDrawDbContext _db;

    public DrawResultRepository(LeagueDrawDbContext db)
    {
        _db = db;
    }

    public async Task SaveAsync(DrawResult drawResult, CancellationToken cancellationToken = default)
    {
        _db.DrawResults.Add(drawResult);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
