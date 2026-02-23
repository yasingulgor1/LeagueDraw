namespace Adesso.LeagueDraw.Domain.ValueObjects;

/// <summary>
/// Value object representing a valid group letter (A through H).
/// </summary>
public sealed class GroupName
{
    private static readonly char[] ValidLetters = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H' };

    public char Letter { get; }

    private GroupName(char letter)
    {
        Letter = letter;
    }

    public static GroupName From(char letter)
    {
        var upper = char.ToUpperInvariant(letter);
        if (!ValidLetters.Contains(upper))
            throw new ArgumentOutOfRangeException(nameof(letter), $"Group name must be one of: {string.Join(", ", ValidLetters)}");
        return new GroupName(upper);
    }

    public static GroupName From(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length != 1)
            throw new ArgumentException("Group name must be a single letter (A-H).", nameof(name));
        return From(name[0]);
    }

    public static IReadOnlyList<GroupName> FirstN(int n)
    {
        if (n < 1 || n > 8)
            throw new ArgumentOutOfRangeException(nameof(n), "Number of groups must be between 1 and 8.");
        return ValidLetters.Take(n).Select(c => new GroupName(c)).ToArray();
    }

    public override string ToString() => Letter.ToString();
}
