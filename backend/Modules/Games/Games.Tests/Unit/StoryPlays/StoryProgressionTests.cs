using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Unit.StoryPlays;

public class StoryProgressionTests
{
    private const double MetersPerDegreeOfLatitude = Math.PI * 6_371_000 / 180;
    private const int CorrectAnswer = 1;
    private const int WrongAnswer = 0;
    private const int SecondEpisodePrice = 20;

    // The episodes come out on the day of publishing, three days later and six days later.
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime SecondEpisodeReleasedAt = PublishedAt.AddDays(3);
    private static readonly DateTime AllReleasedAt = PublishedAt.AddDays(6);
    private static readonly Location Place = new(45.2517, 19.8619);

    private readonly StoryProgression _progression = new();

    private static EpisodeContent CreateContent(string title, int? price) =>
        new(title, "Sat je stao u ponoć.", Place with { },
            new Question("Koliko je sati?", [new AnswerOption("Podne", false), new AnswerOption("Ponoć", true)]), price);

    private static Story CreatePublishedStory()
    {
        var story = new Story("Tajna časovničara", 80, 3, "Kraj.");
        story.AddEpisode(CreateContent("Stari sat", null));
        story.AddEpisode(CreateContent("Radionica", SecondEpisodePrice));
        story.AddEpisode(CreateContent("Poslednji otkucaj", 30));
        story.Publish(PublishedAt);
        return story;
    }

    private static Location MetersNorthOfPlace(double meters) =>
        new(Place.Latitude + meters / MetersPerDegreeOfLatitude, Place.Longitude);

    private StoryPlay StartPlay(Story story) =>
        _progression.Start(story, null, WellKnownUsers.Explorer, PublishedAt);

    private StoryPlay StartPlayWithFirstEpisodeSolved(Story story)
    {
        var play = StartPlay(story);
        play.SolveEpisode(story.Episodes[0].Id, PublishedAt.AddHours(1));
        return play;
    }

    private StoryPlay StartPlayWithLastEpisodeUnlocked(Story story)
    {
        var play = StartPlayWithFirstEpisodeSolved(story);
        play.UnlockEpisode(story.Episodes[1].Id, AllReleasedAt);
        play.SolveEpisode(story.Episodes[1].Id, AllReleasedAt.AddHours(1));
        play.UnlockEpisode(story.Episodes[2].Id, AllReleasedAt.AddHours(2));
        return play;
    }

    [Fact]
    public void Started_story_has_its_first_episode_unlocked()
    {
        var story = CreatePublishedStory();

        var play = _progression.Start(story, null, WellKnownUsers.Explorer, PublishedAt);

        play.StoryId.Should().Be(story.Id);
        play.ExplorerId.Should().Be(WellKnownUsers.Explorer);
        play.StartedAt.Should().Be(PublishedAt);
        play.FinishedAt.Should().BeNull();
        var episode = play.Episodes.Should().ContainSingle().Subject;
        episode.EpisodeId.Should().Be(story.Episodes[0].Id);
        episode.UnlockedAt.Should().Be(PublishedAt);
        episode.SolvedAt.Should().BeNull();
    }

    [Fact]
    public void Retired_story_cannot_be_started()
    {
        var story = CreatePublishedStory();
        story.Retire();

        var start = () => _progression.Start(story, null, WellKnownUsers.Explorer, AllReleasedAt);

        start.Should().Throw<DomainException>();
    }

    [Fact]
    public void Started_story_can_be_unlocked_after_it_is_retired()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithFirstEpisodeSolved(story);
        story.Retire();

        _progression.Unlock(story, play, new CoinAccount(WellKnownUsers.Explorer, 100), story.Episodes[1].Id, AllReleasedAt);

        play.Episodes.Select(episode => episode.EpisodeId).Should().Equal(story.Episodes[0].Id, story.Episodes[1].Id);
    }

    [Fact]
    public void Started_story_can_be_solved_after_it_is_retired()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);
        story.Retire();

        _progression.Solve(story, play, new ExplorerExperience(WellKnownUsers.Explorer, 0), story.Episodes[0].Id, Place,
            CorrectAnswer, AllReleasedAt);

        play.Episodes[0].SolvedAt.Should().Be(AllReleasedAt);
    }

    [Fact]
    public void Episode_is_unlocked_with_exactly_enough_coins_at_the_very_moment_of_its_release()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithFirstEpisodeSolved(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, SecondEpisodePrice);

        _progression.Unlock(story, play, account, story.Episodes[1].Id, SecondEpisodeReleasedAt);

        account.Balance().Should().Be(0);
        play.Episodes.Should().HaveCount(2);
        play.Episodes[1].EpisodeId.Should().Be(story.Episodes[1].Id);
        play.Episodes[1].UnlockedAt.Should().Be(SecondEpisodeReleasedAt);
    }

    [Fact]
    public void Episode_is_not_unlocked_without_enough_coins_and_the_balance_stays_the_same()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithFirstEpisodeSolved(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, SecondEpisodePrice - 1);

        var unlocking = () => _progression.Unlock(story, play, account, story.Episodes[1].Id, AllReleasedAt);

        unlocking.Should().Throw<DomainException>();
        account.Balance().Should().Be(SecondEpisodePrice - 1);
        play.Episodes.Should().ContainSingle();
    }

    [Fact]
    public void Episode_is_not_unlocked_before_its_release_and_the_balance_stays_the_same()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithFirstEpisodeSolved(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, 100);

        var unlocking = () => _progression.Unlock(story, play, account, story.Episodes[1].Id,
            SecondEpisodeReleasedAt.AddSeconds(-1));

        unlocking.Should().Throw<DomainException>();
        account.Balance().Should().Be(100);
        play.Episodes.Should().ContainSingle();
    }

    [Fact]
    public void Episode_is_not_unlocked_before_the_previous_one_is_solved_and_the_balance_stays_the_same()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, 100);

        var unlocking = () => _progression.Unlock(story, play, account, story.Episodes[1].Id, AllReleasedAt);

        unlocking.Should().Throw<DomainException>();
        account.Balance().Should().Be(100);
        play.Episodes.Should().ContainSingle();
    }

    [Fact]
    public void Episode_is_not_unlocked_over_a_locked_one_and_the_balance_stays_the_same()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithFirstEpisodeSolved(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, 100);

        var unlocking = () => _progression.Unlock(story, play, account, story.Episodes[2].Id, AllReleasedAt);

        unlocking.Should().Throw<DomainException>();
        account.Balance().Should().Be(100);
        play.Episodes.Should().ContainSingle();
    }

    [Fact]
    public void Unlocked_episode_is_not_unlocked_again_and_the_balance_stays_the_same()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithLastEpisodeUnlocked(story);
        var account = new CoinAccount(WellKnownUsers.Explorer, 100);

        var unlocking = () => _progression.Unlock(story, play, account, story.Episodes[2].Id, AllReleasedAt.AddHours(3));

        unlocking.Should().Throw<DomainException>();
        account.Balance().Should().Be(100);
        play.Episodes.Should().HaveCount(3);
    }

    [Fact]
    public void Episode_is_solved_just_within_fifty_meters()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);

        _progression.Solve(story, play, new ExplorerExperience(WellKnownUsers.Explorer, 0), story.Episodes[0].Id,
            MetersNorthOfPlace(49.9), CorrectAnswer, AllReleasedAt);

        play.Episodes[0].SolvedAt.Should().Be(AllReleasedAt);
    }

    [Fact]
    public void Episode_is_not_solved_slightly_farther_than_fifty_meters()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);

        var solving = () => _progression.Solve(story, play, new ExplorerExperience(WellKnownUsers.Explorer, 0),
            story.Episodes[0].Id, MetersNorthOfPlace(50.1), CorrectAnswer, AllReleasedAt);

        solving.Should().Throw<DomainException>();
        play.Episodes[0].SolvedAt.Should().BeNull();
    }

    [Theory]
    [InlineData(WrongAnswer)]
    [InlineData(-1)]
    [InlineData(2)]
    public void Episode_is_not_solved_with_a_wrong_or_missing_answer_option(int answer)
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);

        var solving = () => _progression.Solve(story, play, new ExplorerExperience(WellKnownUsers.Explorer, 0),
            story.Episodes[0].Id, Place, answer, AllReleasedAt);

        solving.Should().Throw<DomainException>();
        play.Episodes[0].SolvedAt.Should().BeNull();
    }

    [Fact]
    public void Episode_can_be_solved_after_a_wrong_answer()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);
        var experience = new ExplorerExperience(WellKnownUsers.Explorer, 0);
        var wrongAnswer = () => _progression.Solve(story, play, experience, story.Episodes[0].Id, Place, WrongAnswer, AllReleasedAt);
        wrongAnswer.Should().Throw<DomainException>();

        _progression.Solve(story, play, experience, story.Episodes[0].Id, Place, CorrectAnswer, AllReleasedAt);

        play.Episodes[0].SolvedAt.Should().Be(AllReleasedAt);
    }

    [Fact]
    public void Locked_episode_is_not_solved()
    {
        var story = CreatePublishedStory();
        var play = StartPlay(story);

        var solving = () => _progression.Solve(story, play, new ExplorerExperience(WellKnownUsers.Explorer, 0),
            story.Episodes[1].Id, Place, CorrectAnswer, AllReleasedAt);

        solving.Should().Throw<DomainException>();
        play.Episodes.Should().ContainSingle().Which.SolvedAt.Should().BeNull();
    }

    [Fact]
    public void Solved_last_episode_finishes_the_story_and_brings_its_xp_without_coins()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithLastEpisodeUnlocked(story);
        var experience = new ExplorerExperience(WellKnownUsers.Explorer, 120);
        var finishedAt = AllReleasedAt.AddHours(3);

        _progression.Solve(story, play, experience, story.Episodes[2].Id, Place, CorrectAnswer, finishedAt);

        play.FinishedAt.Should().Be(finishedAt);
        play.Episodes[2].SolvedAt.Should().Be(finishedAt);
        experience.TotalXp.Should().Be(200);
        play.XpAward!.Amount.Should().Be(80);
        play.XpAward.TotalBefore.Should().Be(120);
        play.XpAward.TotalAfter.Should().Be(200);
        play.XpAward.Coins.Should().Be(0);
    }

    [Fact]
    public void Solved_episode_is_not_solved_again_and_brings_no_second_xp()
    {
        var story = CreatePublishedStory();
        var play = StartPlayWithLastEpisodeUnlocked(story);
        var experience = new ExplorerExperience(WellKnownUsers.Explorer, 0);
        var finishedAt = AllReleasedAt.AddHours(3);
        _progression.Solve(story, play, experience, story.Episodes[2].Id, Place, CorrectAnswer, finishedAt);

        var solving = () => _progression.Solve(story, play, experience, story.Episodes[2].Id, Place, CorrectAnswer,
            finishedAt.AddHours(1));

        solving.Should().Throw<DomainException>();
        experience.TotalXp.Should().Be(80);
        play.FinishedAt.Should().Be(finishedAt);
        play.Episodes[2].SolvedAt.Should().Be(finishedAt);
    }
}
