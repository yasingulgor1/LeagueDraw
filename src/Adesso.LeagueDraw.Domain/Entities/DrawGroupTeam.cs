namespace Adesso.LeagueDraw.Domain.Entities;

/// <summary>
/// Join entity: assigns a team to a draw group.
/// </summary>
public class DrawGroupTeam
{
    public int DrawGroupId { get; set; }
    public int TeamId { get; set; }
    public int SortOrder { get; set; }

    public DrawGroup DrawGroup { get; set; } = null!;
    public Team Team { get; set; } = null!;
}
