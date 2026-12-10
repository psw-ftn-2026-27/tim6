using Exploration.Domain.Questionnaires;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Questionnaires;

public class QuestionnaireTests
{
    private static Questionnaire CreateQuestionnaire() =>
        new(WellKnownUsers.Explorer, "Želje za ture", "Kakve ture biste voleli?");

    private static Questionnaire CreatePublishedQuestionnaire()
    {
        var questionnaire = CreateQuestionnaire();
        questionnaire.Publish();
        return questionnaire;
    }

    private static Questionnaire CreateClosedQuestionnaire()
    {
        var questionnaire = CreatePublishedQuestionnaire();
        questionnaire.Close();
        return questionnaire;
    }

    [Theory]
    [InlineData("", "Kakve ture biste voleli?")]
    [InlineData("   ", "Kakve ture biste voleli?")]
    [InlineData("Želje za ture", "")]
    [InlineData("Želje za ture", "   ")]
    public void Questionnaire_requires_a_name_and_a_description(string name, string description)
    {
        var creation = () => new Questionnaire(WellKnownUsers.Explorer, name, description);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Draft_questionnaire_can_be_published()
    {
        var questionnaire = CreateQuestionnaire();

        questionnaire.Publish();

        questionnaire.Status.Should().Be(QuestionnaireStatus.Published);
    }

    [Fact]
    public void Closed_questionnaire_can_be_published_again()
    {
        var questionnaire = CreateClosedQuestionnaire();

        questionnaire.Publish();

        questionnaire.Status.Should().Be(QuestionnaireStatus.Published);
    }

    [Fact]
    public void Published_questionnaire_cannot_be_published_again()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        var publishing = () => questionnaire.Publish();

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_questionnaire_can_be_closed()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        questionnaire.Close();

        questionnaire.Status.Should().Be(QuestionnaireStatus.Closed);
    }

    [Fact]
    public void Draft_questionnaire_cannot_be_closed()
    {
        var questionnaire = CreateQuestionnaire();

        var closing = () => questionnaire.Close();

        closing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Closed_questionnaire_cannot_be_closed_again()
    {
        var questionnaire = CreateClosedQuestionnaire();

        var closing = () => questionnaire.Close();

        closing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_questionnaire_cannot_be_deleted()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        var deleting = () => questionnaire.EnsureDeletable(false);

        deleting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Draft_questionnaire_can_be_deleted()
    {
        var questionnaire = CreateQuestionnaire();

        var deleting = () => questionnaire.EnsureDeletable(false);

        deleting.Should().NotThrow();
    }

    [Fact]
    public void Closed_questionnaire_can_be_deleted()
    {
        var questionnaire = CreateClosedQuestionnaire();

        var deleting = () => questionnaire.EnsureDeletable(false);

        deleting.Should().NotThrow();
    }

    [Fact]
    public void Closed_questionnaire_from_which_a_tour_was_created_cannot_be_deleted()
    {
        var questionnaire = CreateClosedQuestionnaire();

        var deleting = () => questionnaire.EnsureDeletable(true);

        deleting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_questionnaire_accepts_an_answer_from_a_tourist_who_has_not_answered()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        var answering = () => questionnaire.EnsureAcceptsAnswer(false);

        answering.Should().NotThrow();
    }

    [Fact]
    public void Published_questionnaire_does_not_accept_a_second_answer_from_the_same_tourist()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        var answering = () => questionnaire.EnsureAcceptsAnswer(true);

        answering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Draft_questionnaire_does_not_accept_an_answer()
    {
        var questionnaire = CreateQuestionnaire();

        var answering = () => questionnaire.EnsureAcceptsAnswer(false);

        answering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Closed_questionnaire_does_not_accept_an_answer()
    {
        var questionnaire = CreateClosedQuestionnaire();

        var answering = () => questionnaire.EnsureAcceptsAnswer(false);

        answering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_questionnaire_allows_changing_answers()
    {
        var questionnaire = CreatePublishedQuestionnaire();

        var changing = () => questionnaire.EnsureOpenForAnswers();

        changing.Should().NotThrow();
    }

    [Fact]
    public void Draft_questionnaire_does_not_allow_changing_answers()
    {
        var questionnaire = CreateQuestionnaire();

        var changing = () => questionnaire.EnsureOpenForAnswers();

        changing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Closed_questionnaire_does_not_allow_changing_answers()
    {
        var questionnaire = CreateClosedQuestionnaire();

        var changing = () => questionnaire.EnsureOpenForAnswers();

        changing.Should().Throw<DomainException>();
    }
}
