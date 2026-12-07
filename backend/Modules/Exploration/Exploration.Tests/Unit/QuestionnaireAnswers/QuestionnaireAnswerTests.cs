using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.QuestionnaireAnswers;

public class QuestionnaireAnswerTests
{
    private static readonly Location NoviSad = new(45.2551, 19.8451);

    private static QuestionnaireAnswer CreateAnswer() =>
        new(Guid.NewGuid(), WellKnownUsers.Explorer, [TourDifficulty.Easy], ["istorija"], NoviSad, TransportMode.Walking);

    [Fact]
    public void Answer_requires_at_least_one_difficulty()
    {
        var creation = () => new QuestionnaireAnswer(Guid.NewGuid(), WellKnownUsers.Explorer, [], ["istorija"], NoviSad, null);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Answer_requires_at_least_one_tag()
    {
        var creation = () => new QuestionnaireAnswer(Guid.NewGuid(), WellKnownUsers.Explorer, [TourDifficulty.Easy], [], NoviSad, null);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Answer_requires_a_location()
    {
        var creation = () => new QuestionnaireAnswer(Guid.NewGuid(), WellKnownUsers.Explorer, [TourDifficulty.Easy], ["istorija"], null!, null);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Answer_without_transport_is_allowed()
    {
        var answer = new QuestionnaireAnswer(Guid.NewGuid(), WellKnownUsers.Explorer, [TourDifficulty.Hard, TourDifficulty.Easy], ["priroda", "istorija"], NoviSad, null);

        answer.Transport.Should().BeNull();
        answer.Difficulties.Should().Equal(TourDifficulty.Hard, TourDifficulty.Easy);
        answer.Tags.Should().Equal("priroda", "istorija");
    }

    [Fact]
    public void Changed_answer_still_requires_at_least_one_difficulty()
    {
        var answer = CreateAnswer();

        var update = () => answer.Update([], ["priroda"], NoviSad, null);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Changed_answer_still_requires_at_least_one_tag()
    {
        var answer = CreateAnswer();

        var update = () => answer.Update([TourDifficulty.Hard], [], NoviSad, null);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Changed_answer_still_requires_a_location()
    {
        var answer = CreateAnswer();

        var update = () => answer.Update([TourDifficulty.Hard], ["priroda"], null!, null);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Changing_an_answer_keeps_the_time_it_was_first_submitted()
    {
        var answer = CreateAnswer();
        var submittedAt = answer.SubmittedAt;

        answer.Update([TourDifficulty.Hard], ["priroda"], new Location(45.1660, 19.9030), TransportMode.Car);

        answer.SubmittedAt.Should().Be(submittedAt);
        answer.Difficulties.Should().Equal(TourDifficulty.Hard);
        answer.Tags.Should().Equal("priroda");
        answer.Location.Should().Be(new Location(45.1660, 19.9030));
        answer.Transport.Should().Be(TransportMode.Car);
    }
}
