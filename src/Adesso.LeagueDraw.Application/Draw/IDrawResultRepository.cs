using Adesso.LeagueDraw.Domain.Entities;

namespace Adesso.LeagueDraw.Application.Draw;

/// <summary>
/// Persists draw results and their group assignments.
/// </summary>
public interface IDrawResultRepository
{
    Task SaveAsync(DrawResult drawResult, CancellationToken cancellationToken = default);
}
