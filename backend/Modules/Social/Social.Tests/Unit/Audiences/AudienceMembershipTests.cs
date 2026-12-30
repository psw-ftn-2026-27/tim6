using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Audiences;
using Xunit;

namespace Social.Tests.Unit.Audiences;

public class AudienceMembershipTests
{
    [Fact]
    public void A_member_who_has_already_left_the_audience_cannot_leave_it_again()
    {
        var membership = new AudienceMembership(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        membership.Leave();

        var act = () => membership.Leave();

        act.Should().Throw<DomainException>();
    }
}
