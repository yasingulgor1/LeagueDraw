namespace Adesso.LeagueDraw.Domain.Entities;

/// <summary>
/// Result of a draw: who drew, when, and which groups were formed.
/// </summary>
public class DrawResult
{
    public int Id { get; set; }
    public string DrawerFirstName { get; set; } = string.Empty;
    public string DrawerLastName { get; set; } = string.Empty;
    public DateTime DrawnAtUtc { get; set; }
    public int GroupCount { get; set; }

    public ICollection<DrawGroup> Groups { get; set; } = new List<DrawGroup>();
}
