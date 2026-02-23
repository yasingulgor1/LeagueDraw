namespace Adesso.LeagueDraw.Application.Draw;

/// <summary>
/// API response for a draw result (matches the specified JSON shape).
/// </summary>
public sealed class DrawResponse
{
    public IReadOnlyList<GroupResponse> Groups { get; init; } = Array.Empty<GroupResponse>();
}

public sealed class GroupResponse
{
    public string GroupName { get; init; } = string.Empty;
    public IReadOnlyList<TeamResponse> Teams { get; init; } = Array.Empty<TeamResponse>();
}

public sealed class TeamResponse
{
    public string Name { get; init; } = string.Empty;
}
