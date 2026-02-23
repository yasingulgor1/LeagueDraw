namespace Adesso.LeagueDraw.Domain.Entities;

/// <summary>
/// Represents a country that has teams in the league.
/// </summary>
public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
