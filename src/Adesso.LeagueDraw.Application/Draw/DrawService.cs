using Adesso.LeagueDraw.Application.Data;
using Adesso.LeagueDraw.Domain.Entities;
using Adesso.LeagueDraw.Domain.ValueObjects;

namespace Adesso.LeagueDraw.Application.Draw;

/// <summary>
/// Performs the league draw with round-robin assignment and one team per country per group.
/// </summary>
public sealed class DrawService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IDrawResultRepository _drawResultRepository;
    private readonly Random _random;

    public DrawService(
        ITeamRepository teamRepository,
        IDrawResultRepository drawResultRepository,
        Random? random = null)
    {
        _teamRepository = teamRepository;
        _drawResultRepository = drawResultRepository;
        _random = random ?? Random.Shared;
    }

    /// <summary>
    /// Validates group count (4 or 8).
    /// </summary>
    public static bool IsValidGroupCount(int groupCount) =>
        groupCount == 4 || groupCount == 8;

    /// <summary>
    /// Performs the draw, persists the result and returns the response.
    /// </summary>
    public async Task<DrawResponse> PerformDrawAsync(DrawRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsValidGroupCount(request.GroupCount))
            throw new ArgumentOutOfRangeException(nameof(request.GroupCount), "Group count must be 4 or 8.");

        var countries = await _teamRepository.GetCountriesWithTeamsAsync(cancellationToken).ConfigureAwait(false);
        if (countries.Count == 0)
            throw new InvalidOperationException("No countries with teams found. Ensure seed data is loaded.");

        const int expectedCountries = 8;
        const int teamsPerCountry = 4;
        if (countries.Count != expectedCountries || countries.Any(c => c.Teams.Count != teamsPerCountry))
            throw new InvalidOperationException($"Expected {expectedCountries} countries with {teamsPerCountry} teams each.");

        var shuffledCountries = countries
            .OrderBy(_ => _random.Next())
            .Select(c => c.Teams.OrderBy(_ => _random.Next()).ToList())
            .ToList();

        var groupNames = GroupName.FirstN(request.GroupCount);
        var groupAssignments = groupNames
            .Select((gn, i) => new GroupAssignment(gn.ToString(), i, new List<Team>()))
            .ToList();

        // Distribute teams ensuring no two teams from the same country in the same group.
        // For 4 groups (halves=1): each country puts team[t] → group[t] (1 team per group, 8 teams total per group).
        // For 8 groups (halves=2): even-indexed countries fill groups 0-3, odd-indexed fill groups 4-7.
        int halves = request.GroupCount / teamsPerCountry;
        for (int c = 0; c < shuffledCountries.Count; c++)
        {
            int startGroup = (c % halves) * teamsPerCountry;
            for (int t = 0; t < teamsPerCountry; t++)
                groupAssignments[startGroup + t].Teams.Add(shuffledCountries[c][t]);
        }

        var drawnAtUtc = DateTime.UtcNow;
        var drawResult = new DrawResult
        {
            DrawerFirstName = request.FirstName,
            DrawerLastName = request.LastName,
            DrawnAtUtc = drawnAtUtc,
            GroupCount = request.GroupCount,
            Groups = groupAssignments.Select(a => new DrawGroup
            {
                GroupName = a.GroupName,
                SortOrder = a.SortOrder,
                DrawGroupTeams = a.Teams.Select((t, ti) => new DrawGroupTeam
                {
                    TeamId = t.Id,
                    SortOrder = ti
                }).ToList()
            }).ToList()
        };

        await _drawResultRepository.SaveAsync(drawResult, cancellationToken).ConfigureAwait(false);

        return ToResponse(groupAssignments);
    }

    private static DrawResponse ToResponse(List<GroupAssignment> groupAssignments)
    {
        var groups = groupAssignments.Select(a => new GroupResponse
        {
            GroupName = a.GroupName,
            Teams = a.Teams.Select(t => new TeamResponse { Name = t.Name }).ToList()
        }).ToList();

        return new DrawResponse { Groups = groups };
    }

    private sealed class GroupAssignment
    {
        public string GroupName { get; }
        public int SortOrder { get; }
        public List<Team> Teams { get; }

        public GroupAssignment(string groupName, int sortOrder, List<Team> teams)
        {
            GroupName = groupName;
            SortOrder = sortOrder;
            Teams = teams;
        }
    }
}
