using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Xunit;

namespace Games.Tests.Unit.StoryPlays;

public class StoryStatisticsCalculatorTests
{
    private const int ReleaseGapInDays = 3;

    private static readonly DateTime PublishedAt = new(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LongAfterPublishing = PublishedAt.AddDays(100);

    private readonly StoryStatisticsCalculator _calculator = new();

    private static EpisodeContent CreateContent(string title, int? price) =>
        new(title, "Sat je stao u ponoć.", new Location(45.2517, 19.8619),
            new Question("Koliko je sati?", [new AnswerOption("Podne", false), new AnswerOption("Ponoć", true)]), price);

    private static Story CreatePublishedStory(int releaseGapInDays = ReleaseGapInDays)
    {
        var story = new Story("Tajna časovničara", 80, releaseGapInDays, "Kraj.");
        story.AddEpisode(CreateContent("Stari sat", null));
        story.AddEpisode(CreateContent("Radionica", 20));
        story.AddEpisode(CreateContent("Poslednji otkucaj", 30));
        story.Publish(PublishedAt);
        return story;
    }

    // Solves one episode after another at the given moments, each unlocked right before it is solved. The
    // play is finished when all three are solved.
    private static StoryPlay CreatePlay(Story story, DateTime startedAt, params DateTime[] solvedAt)
    {
        var play = new StoryPlay(story.Id, Guid.NewGuid(), story.Episodes[0].Id, startedAt);
        for (var i = 0; i < solvedAt.Length; i++)
        {
            if (i > 0)
            {
                play.UnlockEpisode(story.Episodes[i].Id, solvedAt[i]);
            }
            play.SolveEpisode(story.Episodes[i].Id, solvedAt[i]);
        }
        if (solvedAt.Length == story.Episodes.Count)
        {
            play.Finish(new ExplorerExperience(play.ExplorerId, 0).AwardWithoutCoins(story.Xp), solvedAt[^1]);
        }
        return play;
    }

    [Fact]
    public void Results_count_all_plays_but_only_finished_ones_make_the_average_duration()
    {
        var story = CreatePublishedStory();
        var finishedInEightDays = CreatePlay(story, PublishedAt, PublishedAt.AddDays(1), PublishedAt.AddDays(4), PublishedAt.AddDays(8));
        var finishedInTenDays = CreatePlay(story, PublishedAt.AddDays(1), PublishedAt.AddDays(2), PublishedAt.AddDays(5), PublishedAt.AddDays(11));
        var withSecondUnlocked = CreatePlay(story, PublishedAt, PublishedAt.AddDays(2));
        withSecondUnlocked.UnlockEpisode(story.Episodes[1].Id, PublishedAt.AddDays(4));
        var justStarted = CreatePlay(story, PublishedAt.AddDays(11));

        var results = _calculator.Calculate(story,
            [finishedInEightDays, finishedInTenDays, withSecondUnlocked, justStarted], PublishedAt.AddDays(12));

        results.StartedCount.Should().Be(4);
        results.FinishedCount.Should().Be(2);
        results.FinishedPercentage.Should().Be(50);
        results.SpentCoins.Should().Be(3 * 20 + 2 * 30);
        results.AverageDuration.Should().Be(TimeSpan.FromDays(9));
        results.Episodes.Should().Equal(
            new EpisodeResults(1, 4, 3, 0, false),
            new EpisodeResults(2, 3, 2, 0, false),
            new EpisodeResults(3, 2, 2, 0, false));
    }

    [Fact]
    public void Story_that_nobody_started_has_no_percentage_and_no_average_duration()
    {
        var results = _calculator.Calculate(CreatePublishedStory(), [], LongAfterPublishing);

        results.StartedCount.Should().Be(0);
        results.FinishedPercentage.Should().BeNull();
        results.AverageDuration.Should().BeNull();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    public void Explorer_gave_up_only_when_more_than_fourteen_days_passed_since_the_release(int secondsOver, int abandoned)
    {
        var story = CreatePublishedStory();
        var play = CreatePlay(story, PublishedAt, PublishedAt.AddDays(1));
        var releasedAt = PublishedAt.AddDays(ReleaseGapInDays);

        var results = _calculator.Calculate(story, [play], releasedAt.AddDays(14).AddSeconds(secondsOver));

        results.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(0, abandoned, 0);
    }

    // The second episode comes out 30 days after publishing.
    [Theory]
    [InlineData(20)]
    [InlineData(40)]
    public void Explorer_who_waited_for_the_next_episode_did_not_give_up(int daysAfterPublishing)
    {
        var story = CreatePublishedStory(releaseGapInDays: 30);
        var play = CreatePlay(story, PublishedAt, PublishedAt.AddDays(1));

        var results = _calculator.Calculate(story, [play], PublishedAt.AddDays(daysAfterPublishing));

        results.Episodes.Should().OnlyContain(episode => episode.AbandonedCount == 0);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    public void Deadline_of_an_already_released_episode_counts_from_solving_the_previous_one(int secondsOver, int abandoned)
    {
        var story = CreatePublishedStory();
        var solvedAt = PublishedAt.AddDays(10);
        var play = CreatePlay(story, PublishedAt, solvedAt);

        var results = _calculator.Calculate(story, [play], solvedAt.AddDays(14).AddSeconds(secondsOver));

        results.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(0, abandoned, 0);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    public void Deadline_of_the_first_episode_counts_from_the_start_of_the_play(int secondsOver, int abandoned)
    {
        var story = CreatePublishedStory();
        var startedAt = PublishedAt.AddDays(50);
        var play = CreatePlay(story, startedAt);

        var results = _calculator.Calculate(story, [play], startedAt.AddDays(14).AddSeconds(secondsOver));

        results.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(abandoned, 0, 0);
    }

    [Fact]
    public void Explorer_gives_up_on_one_episode_only_even_if_it_was_never_unlocked()
    {
        var story = CreatePublishedStory();
        var play = CreatePlay(story, PublishedAt, PublishedAt.AddDays(1));

        var results = _calculator.Calculate(story, [play], LongAfterPublishing);

        results.Episodes.Select(episode => episode.UnlockedCount).Should().Equal(1, 0, 0);
        results.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(0, 1, 0);
    }

    [Fact]
    public void Explorer_who_finished_the_story_did_not_give_up_even_after_solving_an_episode_for_long()
    {
        var story = CreatePublishedStory();
        var play = CreatePlay(story, PublishedAt, PublishedAt.AddDays(1), PublishedAt.AddDays(40), PublishedAt.AddDays(80));

        var results = _calculator.Calculate(story, [play], LongAfterPublishing);

        results.Episodes.Should().OnlyContain(episode => episode.AbandonedCount == 0);
    }

    [Fact]
    public void All_episodes_that_most_explorers_gave_up_on_are_highlighted()
    {
        var story = CreatePublishedStory();
        var plays = new[]
        {
            CreatePlay(story, PublishedAt),
            CreatePlay(story, PublishedAt),
            CreatePlay(story, PublishedAt, PublishedAt.AddDays(1)),
            CreatePlay(story, PublishedAt, PublishedAt.AddDays(1), PublishedAt.AddDays(4)),
            CreatePlay(story, PublishedAt, PublishedAt.AddDays(1), PublishedAt.AddDays(4))
        };

        var results = _calculator.Calculate(story, plays, LongAfterPublishing);

        results.Episodes.Select(episode => episode.AbandonedCount).Should().Equal(2, 1, 2);
        results.Episodes.Select(episode => episode.IsHighlighted).Should().Equal(true, false, true);
    }

    [Fact]
    public void No_episode_is_highlighted_while_nobody_gave_up()
    {
        var story = CreatePublishedStory();
        var play = CreatePlay(story, PublishedAt);

        var results = _calculator.Calculate(story, [play], PublishedAt.AddDays(1));

        results.Episodes.Should().OnlyContain(episode => !episode.IsHighlighted);
    }
}
