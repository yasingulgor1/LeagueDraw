namespace Adesso.LeagueDraw.Domain.Entities;

/// <summary>
/// A group within a draw result (e.g. Group A) with its assigned teams.
/// </summary>
public class DrawGroup
{
    public int Id { get; set; }
    public int DrawResultId { get; set; }
    public string GroupName { get; set; } = string.Empty; // A, B, ...
    public int SortOrder { get; set; }

    public DrawResult DrawResult { get; set; } = null!;
    public ICollection<DrawGroupTeam> DrawGroupTeams { get; set; } = new List<DrawGroupTeam>();
}
