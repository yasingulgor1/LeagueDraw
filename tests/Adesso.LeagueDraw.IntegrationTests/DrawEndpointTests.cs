using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Adesso.LeagueDraw.Application.Draw;
using FluentAssertions;
using Xunit;

namespace Adesso.LeagueDraw.IntegrationTests;

public class DrawEndpointTests : IClassFixture<LeagueDrawApiFixture>
{
    private readonly HttpClient _client;

    public DrawEndpointTests(LeagueDrawApiFixture factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostDraw_ValidRequest_Returns200AndValidStructure()
    {
        var request = new DrawRequest
        {
            GroupCount = 8,
            FirstName = "Test",
            LastName = "User"
        };

        var response = await _client.PostAsJsonAsync("/api/draw", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<DrawResponse>();
        body.Should().NotBeNull();
        body!.Groups.Should().HaveCount(8);
        foreach (var g in body.Groups)
        {
            g.GroupName.Should().MatchRegex("^[A-H]$");
            g.Teams.Should().HaveCount(4);
            g.Teams.Should().OnlyContain(t => !string.IsNullOrWhiteSpace(t.Name));
        }
        body.Groups.SelectMany(g => g.Teams).Should().HaveCount(32);
    }

    [Fact]
    public async Task PostDraw_GroupCount4_ReturnsFourGroupsWithEightTeamsEach()
    {
        var request = new DrawRequest { GroupCount = 4, FirstName = "Ali", LastName = "Veli" };

        var response = await _client.PostAsJsonAsync("/api/draw", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<DrawResponse>();
        body!.Groups.Should().HaveCount(4);
        body.Groups.Select(g => g.GroupName).Should().BeEquivalentTo("A", "B", "C", "D");
        foreach (var g in body.Groups)
            g.Teams.Should().HaveCount(8);
    }

    [Fact]
    public async Task PostDraw_InvalidGroupCount_Returns400()
    {
        var request = new { groupCount = 6, firstName = "A", lastName = "B" };

        var response = await _client.PostAsJsonAsync("/api/draw", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDraw_MissingFirstName_Returns400()
    {
        var request = new { groupCount = 8, firstName = "", lastName = "Soyad" };

        var response = await _client.PostAsJsonAsync("/api/draw", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDraw_ResponseUsesCamelCase()
    {
        var request = new DrawRequest { GroupCount = 8, FirstName = "X", LastName = "Y" };
        var response = await _client.PostAsJsonAsync("/api/draw", request);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        json.Should().Contain("groups").And.Contain("groupName").And.Contain("teams").And.Contain("name");
    }
}
