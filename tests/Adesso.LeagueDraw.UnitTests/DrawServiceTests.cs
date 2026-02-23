using Adesso.LeagueDraw.Application.Data;
using Adesso.LeagueDraw.Application.Draw;
using Adesso.LeagueDraw.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace Adesso.LeagueDraw.UnitTests;

public class DrawServiceTests
{
    private static IReadOnlyList<Country> CreateSeedCountriesWithTeams()
    {
        var countries = new List<Country>();
        var teamId = 1;
        var countryNames = new[] { "Türkiye", "Almanya", "Fransa", "Hollanda", "Portekiz", "İtalya", "İspanya", "Belçika" };
        var citySuffixes = new[] { "A", "B", "C", "D" };
        for (int c = 0; c < 8; c++)
        {
            var country = new Country { Id = c + 1, Name = countryNames[c] };
            for (int t = 0; t < 4; t++)
            {
                country.Teams.Add(new Team
                {
                    Id = teamId++,
                    Name = $"Adesso {countryNames[c]}{citySuffixes[t]}",
                    CountryId = country.Id,
                    Country = country
                });
            }
            countries.Add(country);
        }
        return countries;
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(8, true)]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(5, false)]
    [InlineData(6, false)]
    [InlineData(7, false)]
    [InlineData(9, false)]
    public void IsValidGroupCount_ReturnsExpected(int groupCount, bool expected)
    {
        DrawService.IsValidGroupCount(groupCount).Should().Be(expected);
    }

    [Fact]
    public async Task PerformDrawAsync_WhenGroupCountInvalid_ThrowsArgumentOutOfRangeException()
    {
        var teamRepo = new Mock<ITeamRepository>();
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object);

        var act = () => sut.PerformDrawAsync(new DrawRequest { GroupCount = 6, FirstName = "A", LastName = "B" });

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>()
            .WithParameterName("GroupCount");
        drawRepo.Verify(d => d.SaveAsync(It.IsAny<DrawResult>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PerformDrawAsync_WhenNoCountries_ThrowsInvalidOperationException()
    {
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Country>().ToList());
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object);

        var act = () => sut.PerformDrawAsync(new DrawRequest { GroupCount = 8, FirstName = "A", LastName = "B" });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*No countries with teams*");
        drawRepo.Verify(d => d.SaveAsync(It.IsAny<DrawResult>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PerformDrawAsync_WithValidRequest_ReturnsCorrectGroupCountAndTeamCount()
    {
        var countries = CreateSeedCountriesWithTeams();
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(countries.ToList());
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object, new Random(42));

        var result = await sut.PerformDrawAsync(
            new DrawRequest { GroupCount = 8, FirstName = "Test", LastName = "User" });

        result.Should().NotBeNull();
        result.Groups.Should().HaveCount(8);
        foreach (var g in result.Groups)
        {
            g.Teams.Should().HaveCount(4);
            g.GroupName.Should().MatchRegex("^[A-H]$");
        }
        result.Groups.SelectMany(g => g.Teams).Should().HaveCount(32);
        drawRepo.Verify(d => d.SaveAsync(It.IsAny<DrawResult>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PerformDrawAsync_WithFourGroups_ReturnsFourGroupsWithEightTeamsEach()
    {
        var countries = CreateSeedCountriesWithTeams();
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(countries.ToList());
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object, new Random(123));

        var result = await sut.PerformDrawAsync(
            new DrawRequest { GroupCount = 4, FirstName = "X", LastName = "Y" });

        result.Groups.Should().HaveCount(4);
        result.Groups.Select(g => g.GroupName).Should().BeEquivalentTo("A", "B", "C", "D");
        foreach (var g in result.Groups)
            g.Teams.Should().HaveCount(8);
        result.Groups.SelectMany(g => g.Teams).Should().HaveCount(32);
    }

    [Fact]
    public async Task PerformDrawAsync_EachGroupHasNoDuplicateCountry()
    {
        var countries = CreateSeedCountriesWithTeams();
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(countries.ToList());
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object, new Random(999));

        var result = await sut.PerformDrawAsync(
            new DrawRequest { GroupCount = 8, FirstName = "A", LastName = "B" });

        foreach (var group in result.Groups)
        {
            var countryIdsInGroup = group.Teams
                .Select(t => countries.SelectMany(c => c.Teams).FirstOrDefault(ct => ct.Name == t.Name)?.CountryId ?? 0)
                .Where(id => id != 0)
                .ToList();
            countryIdsInGroup.Should().OnlyHaveUniqueItems(
                "each group must have at most one team per country");
        }
    }

    [Fact]
    public async Task PerformDrawAsync_WithFourGroups_EachGroupHasNoDuplicateCountry()
    {
        var countries = CreateSeedCountriesWithTeams();
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(countries.ToList());
        var drawRepo = new Mock<IDrawResultRepository>();
        var sut = new DrawService(teamRepo.Object, drawRepo.Object, new Random(42));

        var result = await sut.PerformDrawAsync(
            new DrawRequest { GroupCount = 4, FirstName = "A", LastName = "B" });

        foreach (var group in result.Groups)
        {
            var countryIdsInGroup = group.Teams
                .Select(t => countries.SelectMany(c => c.Teams).FirstOrDefault(ct => ct.Name == t.Name)?.CountryId ?? 0)
                .Where(id => id != 0)
                .ToList();
            countryIdsInGroup.Should().OnlyHaveUniqueItems(
                "each group must have at most one team per country");
        }
    }

    [Fact]
    public async Task PerformDrawAsync_SavedDrawResult_HasDrawerNameAndGroupCount()
    {
        var countries = CreateSeedCountriesWithTeams();
        var teamRepo = new Mock<ITeamRepository>();
        teamRepo.Setup(r => r.GetCountriesWithTeamsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(countries.ToList());
        DrawResult? captured = null;
        var drawRepo = new Mock<IDrawResultRepository>();
        drawRepo.Setup(d => d.SaveAsync(It.IsAny<DrawResult>(), It.IsAny<CancellationToken>()))
            .Callback<DrawResult, CancellationToken>((r, _) => captured = r)
            .Returns(Task.CompletedTask);
        var sut = new DrawService(teamRepo.Object, drawRepo.Object, new Random(1));

        await sut.PerformDrawAsync(
            new DrawRequest { GroupCount = 8, FirstName = "Ali", LastName = "Veli" });

        captured.Should().NotBeNull();
        captured!.DrawerFirstName.Should().Be("Ali");
        captured.DrawerLastName.Should().Be("Veli");
        captured.GroupCount.Should().Be(8);
        captured.Groups.Should().HaveCount(8);
    }
}
