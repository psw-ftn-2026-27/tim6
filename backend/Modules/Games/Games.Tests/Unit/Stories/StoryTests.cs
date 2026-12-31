using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Stories;

public class StoryTests
{
    private static readonly DateTime PublishedAt = new(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc);

    private static EpisodeContent CreateContent(int? price) =>
        new("Stari sat", "Sat je stao u ponoć.", new Location(45.2517, 19.8619),
            new Question("Koliko je sati?", [new AnswerOption("Ponoć", true), new AnswerOption("Podne", false)]), price);

    // The episode with number N costs N * 10 coins, except the first one, which is free.
    private static Story CreateStory(int episodeCount, int releaseGapInDays = 3, string? finalText = "Kraj.")
    {
        var story = new Story("Tajna časovničara", 80, releaseGapInDays, finalText);
        for (var number = 1; number <= episodeCount; number++)
        {
            story.AddEpisode(CreateContent(number == 1 ? null : number * 10));
        }
        return story;
    }

    private static Story CreatePublishedStory()
    {
        var story = CreateStory(3);
        story.Publish(PublishedAt);
        return story;
    }

    private static Story CreateRetiredStory()
    {
        var story = CreatePublishedStory();
        story.Retire();
        return story;
    }

    private static Story CreateArchivedStory()
    {
        var story = CreateRetiredStory();
        story.Archive();
        return story;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Xp_within_one_to_a_hundred_is_accepted(int xp)
    {
        var story = new Story("Tajna", xp, 3, null);

        story.Xp.Should().Be(xp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Xp_outside_one_to_a_hundred_is_rejected(int xp)
    {
        var creation = () => new Story("Tajna", xp, 3, null);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    public void Release_gap_within_zero_to_thirty_days_is_accepted(int releaseGapInDays)
    {
        var story = new Story("Tajna", 80, releaseGapInDays, null);

        story.ReleaseGapInDays.Should().Be(releaseGapInDays);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(31)]
    public void Release_gap_outside_zero_to_thirty_days_is_rejected(int releaseGapInDays)
    {
        var creation = () => new Story("Tajna", 80, releaseGapInDays, null);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(80, 31)]
    public void Draft_is_not_edited_to_xp_or_a_release_gap_outside_the_limits(int xp, int releaseGapInDays)
    {
        var story = CreateStory(0);

        var edit = () => story.EditDetails("Tajna", xp, releaseGapInDays, null);

        edit.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Episode_price_within_one_to_a_hundred_is_accepted(int price)
    {
        var content = CreateContent(price);

        content.Price.Should().Be(price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Episode_price_outside_one_to_a_hundred_is_rejected(int price)
    {
        var creation = () => CreateContent(price);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void First_episode_cannot_be_added_with_a_price()
    {
        var story = CreateStory(0);

        var adding = () => story.AddEpisode(CreateContent(10));

        adding.Should().Throw<DomainException>();
        story.Episodes.Should().BeEmpty();
    }

    [Fact]
    public void First_episode_cannot_get_a_price_later()
    {
        var story = CreateStory(2);

        var edit = () => story.EditEpisode(story.Episodes[0].Id, CreateContent(10));

        edit.Should().Throw<DomainException>();
        story.Episodes[0].Content.Price.Should().BeNull();
    }

    [Fact]
    public void Episode_moved_up_to_the_first_place_loses_its_price_and_the_former_first_lacks_one()
    {
        var story = CreateStory(3);
        var first = story.Episodes[0];
        var second = story.Episodes[1];

        story.MoveEpisodeUp(second.Id);

        story.Episodes.Take(2).Should().Equal(second, first);
        second.Content.Price.Should().BeNull();
        first.MissingParts().Should().Equal("price");
    }

    [Fact]
    public void Moving_the_first_episode_down_makes_the_next_one_free()
    {
        var story = CreateStory(3);
        var second = story.Episodes[1];

        story.MoveEpisodeDown(story.Episodes[0].Id);

        second.Number.Should().Be(1);
        second.Content.Price.Should().BeNull();
    }

    [Fact]
    public void Removing_the_first_episode_makes_the_next_one_free()
    {
        var story = CreateStory(3);
        var second = story.Episodes[1];

        story.RemoveEpisode(story.Episodes[0].Id);

        second.Number.Should().Be(1);
        second.Content.Price.Should().BeNull();
    }

    [Fact]
    public void Removing_a_middle_episode_leaves_numbers_without_gaps_and_the_other_prices()
    {
        var story = CreateStory(4);

        story.RemoveEpisode(story.Episodes[1].Id);

        story.Episodes.Select(episode => episode.Number).Should().Equal(1, 2, 3);
        story.Episodes.Select(episode => episode.Content.Price).Should().Equal(null, 30, 40);
    }

    [Fact]
    public void Moving_an_episode_down_leaves_numbers_without_gaps()
    {
        var story = CreateStory(4);
        var second = story.Episodes[1];

        story.MoveEpisodeDown(second.Id);

        second.Number.Should().Be(3);
        story.Episodes.Select(episode => episode.Number).Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void First_episode_cannot_move_up()
    {
        var story = CreateStory(3);

        var move = () => story.MoveEpisodeUp(story.Episodes[0].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Last_episode_cannot_move_down()
    {
        var story = CreateStory(3);

        var move = () => story.MoveEpisodeDown(story.Episodes[2].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Total_price_is_the_sum_of_the_episode_prices()
    {
        var story = CreateStory(3);

        var totalPrice = story.TotalPrice();

        totalPrice.Should().Be(50);
    }

    [Fact]
    public void Complete_story_lacks_nothing()
    {
        var story = CreateStory(3);

        var missing = story.MissingForPublishing();

        missing.Should().BeEmpty();
    }

    [Fact]
    public void Complete_story_is_published_at_the_given_time()
    {
        var story = CreateStory(3);

        story.Publish(PublishedAt);

        story.Status.Should().Be(ChallengeStatus.Published);
        story.FirstPublishedAt.Should().Be(PublishedAt);
    }

    [Fact]
    public void Story_with_two_episodes_lacks_an_episode_and_cannot_be_published()
    {
        var story = CreateStory(2);

        var publishing = () => story.Publish(PublishedAt);

        publishing.Should().Throw<DomainException>();
        story.MissingForPublishing().Should().ContainSingle().Which.Should().Contain("3 episodes");
    }

    [Fact]
    public void Story_without_a_final_text_lacks_it_and_cannot_be_published()
    {
        var story = CreateStory(3, finalText: " ");

        var publishing = () => story.Publish(PublishedAt);

        publishing.Should().Throw<DomainException>();
        story.MissingForPublishing().Should().ContainSingle().Which.Should().Contain("final text");
    }

    [Fact]
    public void Story_with_an_empty_fourth_episode_lists_all_its_missing_parts_and_cannot_be_published()
    {
        var story = CreateStory(3);
        story.AddEpisode(new EpisodeContent(null, " ", null, null, null));

        var publishing = () => story.Publish(PublishedAt);

        publishing.Should().Throw<DomainException>();
        story.Episodes[3].MissingParts().Should().Equal("title", "story part", "location", "question", "price");
        story.MissingForPublishing().Should().HaveCount(5).And.OnlyContain(message => message.Contains("Episode 4"));
    }

    [Theory]
    [InlineData(3, 3, 6)]
    [InlineData(0, 0, 0)]
    public void First_episode_comes_out_on_day_zero_and_each_next_one_a_release_gap_later(int releaseGapInDays,
        int secondDay, int thirdDay)
    {
        var story = CreateStory(3, releaseGapInDays);

        var days = story.Episodes.Select(episode => story.ReleaseDay(episode.Id));

        days.Should().Equal(0, secondDay, thirdDay);
    }

    [Fact]
    public void Draft_has_no_release_moments()
    {
        var story = CreateStory(3);

        var moment = story.ReleaseMoment(story.Episodes[0].Id);

        moment.Should().BeNull();
    }

    [Fact]
    public void Retired_story_keeps_its_release_moments()
    {
        var story = CreatePublishedStory();

        story.Retire();

        story.Episodes.Select(episode => story.ReleaseMoment(episode.Id))
            .Should().Equal(PublishedAt, PublishedAt.AddDays(3), PublishedAt.AddDays(6));
    }

    [Fact]
    public void Republished_story_keeps_its_release_moments()
    {
        var story = CreateRetiredStory();

        story.Publish(PublishedAt.AddDays(40));

        story.Status.Should().Be(ChallengeStatus.Published);
        story.Episodes.Select(episode => story.ReleaseMoment(episode.Id))
            .Should().Equal(PublishedAt, PublishedAt.AddDays(3), PublishedAt.AddDays(6));
    }

    [Fact]
    public void Published_story_details_cannot_be_edited()
    {
        var story = CreatePublishedStory();

        var edit = () => story.EditDetails("Nova tajna", 50, 1, "Novi kraj.");

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Retired_story_details_cannot_be_edited()
    {
        var story = CreateRetiredStory();

        var edit = () => story.EditDetails("Nova tajna", 50, 1, "Novi kraj.");

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_story_gets_no_new_episode()
    {
        var story = CreatePublishedStory();

        var adding = () => story.AddEpisode(CreateContent(10));

        adding.Should().Throw<DomainException>();
    }

    [Fact]
    public void Episode_of_a_published_story_cannot_be_edited()
    {
        var story = CreatePublishedStory();

        var edit = () => story.EditEpisode(story.Episodes[1].Id, CreateContent(10));

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Episode_of_a_published_story_cannot_be_removed()
    {
        var story = CreatePublishedStory();

        var removal = () => story.RemoveEpisode(story.Episodes[1].Id);

        removal.Should().Throw<DomainException>();
    }

    [Fact]
    public void Episode_of_a_published_story_cannot_move_up()
    {
        var story = CreatePublishedStory();

        var move = () => story.MoveEpisodeUp(story.Episodes[1].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Episode_of_a_published_story_cannot_move_down()
    {
        var story = CreatePublishedStory();

        var move = () => story.MoveEpisodeDown(story.Episodes[1].Id);

        move.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_story_cannot_be_published_again()
    {
        var story = CreatePublishedStory();

        var publishing = () => story.Publish(PublishedAt);

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Archived_story_cannot_be_published()
    {
        var story = CreateArchivedStory();

        var publishing = () => story.Publish(PublishedAt);

        publishing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Draft_cannot_be_retired()
    {
        var story = CreateStory(3);

        var retiring = () => story.Retire();

        retiring.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_story_cannot_be_archived()
    {
        var story = CreatePublishedStory();

        var archiving = () => story.Archive();

        archiving.Should().Throw<DomainException>();
    }

    [Fact]
    public void Draft_can_be_deleted()
    {
        var story = CreateStory(1);

        var deletion = () => story.Delete(false);

        deletion.Should().NotThrow();
    }

    [Fact]
    public void Archived_story_can_be_deleted()
    {
        var story = CreateArchivedStory();

        var deletion = () => story.Delete(false);

        deletion.Should().NotThrow();
    }

    [Fact]
    public void Archived_story_that_somebody_started_cannot_be_deleted()
    {
        var story = CreateArchivedStory();

        var deletion = () => story.Delete(true);

        deletion.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_story_cannot_be_deleted()
    {
        var story = CreatePublishedStory();

        var deletion = () => story.Delete(false);

        deletion.Should().Throw<DomainException>();
    }

    [Fact]
    public void Retired_story_cannot_be_deleted()
    {
        var story = CreateRetiredStory();

        var deletion = () => story.Delete(false);

        deletion.Should().Throw<DomainException>();
    }
}
