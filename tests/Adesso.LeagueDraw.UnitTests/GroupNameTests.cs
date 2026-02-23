using Adesso.LeagueDraw.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Adesso.LeagueDraw.UnitTests;

public class GroupNameTests
{
    [Theory]
    [InlineData('A')]
    [InlineData('H')]
    [InlineData('a')]
    [InlineData('h')]
    public void From_ValidLetter_ReturnsGroupName(char letter)
    {
        var name = GroupName.From(letter);
        name.Letter.Should().Be(char.ToUpperInvariant(letter));
        name.ToString().Should().Be(char.ToUpperInvariant(letter).ToString());
    }

    [Theory]
    [InlineData('I')]
    [InlineData('Z')]
    [InlineData('0')]
    public void From_InvalidLetter_Throws(char letter)
    {
        var act = () => GroupName.From(letter);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void FirstN_4_ReturnsAThroughD()
    {
        var names = GroupName.FirstN(4);
        names.Select(n => n.ToString()).Should().BeEquivalentTo("A", "B", "C", "D");
    }

    [Fact]
    public void FirstN_8_ReturnsAThroughH()
    {
        var names = GroupName.FirstN(8);
        names.Select(n => n.ToString()).Should().BeEquivalentTo("A", "B", "C", "D", "E", "F", "G", "H");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void FirstN_OutOfRange_Throws(int n)
    {
        var act = () => GroupName.FirstN(n);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
