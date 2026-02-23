namespace Adesso.LeagueDraw.Application.Draw;

/// <summary>
/// Request to perform a league draw.
/// </summary>
public sealed class DrawRequest
{
    /// <summary>Number of groups: 4 or 8.</summary>
    public int GroupCount { get; init; }

    /// <summary>First name of the person performing the draw.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Last name of the person performing the draw.</summary>
    public string LastName { get; init; } = string.Empty;
}
