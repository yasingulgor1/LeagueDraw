namespace Adesso.LeagueDraw.Domain.Entities;

/// <summary>
/// Represents a team belonging to a country.
/// </summary>
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }

    public Country Country { get; set; } = null!;
    public ICollection<DrawGroupTeam> DrawGroupTeams { get; set; } = new List<DrawGroupTeam>();
}
