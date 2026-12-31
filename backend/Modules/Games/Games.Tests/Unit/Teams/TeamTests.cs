using FluentAssertions;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Teams;

public class TeamTests
{
    private static readonly DateTime FormedAt = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Luka = Guid.NewGuid();
    private static readonly Guid Mila = Guid.NewGuid();
    private static readonly Guid Ana = Guid.NewGuid();

    [Fact]
    public void Explorer_who_is_not_a_member_cannot_rename_the_team()
    {
        var team = new Team(new TeamName("Team: Centar u grupi"), [Luka, Mila], FormedAt);

        var rename = () => team.Rename(Ana, new TeamName("Naša ekipa"));

        rename.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_who_is_not_a_member_cannot_leave_the_team()
    {
        var team = new Team(new TeamName("Team: Centar u grupi"), [Luka, Mila], FormedAt);

        var leave = () => team.Leave(Ana);

        leave.Should().Throw<DomainException>();
    }

    [Fact]
    public void Member_leaving_a_team_of_two_reports_that_one_member_is_left()
    {
        var team = new Team(new TeamName("Team: Centar u grupi"), [Luka, Mila], FormedAt);

        var tooFew = team.Leave(Luka);

        tooFew.Should().BeTrue();
    }

    [Fact]
    public void Member_leaving_a_team_of_three_leaves_a_team_of_two()
    {
        var team = new Team(new TeamName("Team: Centar u grupi"), [Luka, Mila, Ana], FormedAt);

        var tooFew = team.Leave(Luka);

        tooFew.Should().BeFalse();
        team.Members.Select(member => member.TouristId).Should().BeEquivalentTo([Mila, Ana]);
    }
}
