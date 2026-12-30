using System.Net.Http.Json;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.AudienceAnnouncing;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.AudienceAnnouncing;

public class AudienceAnnouncingQueryTests : BaseIntegrationTest
{
    private const string Url = "/api/social/audiences/announcements";

    public AudienceAnnouncingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_can_choose_only_from_their_own_published_tours_that_are_not_announced_yet()
    {
        var author = WellKnownUsers.SecondExplorer;
        var announcedTourIds = AudienceAnnouncementSeed.All.Select(announcement => announcement.TourId);
        var expected = TourSeed.All
            .Where(tour => tour.AuthorId == author && tour.Status == TourStatus.Published
                && !announcedTourIds.Contains(tour.Id))
            .Select(tour => new AnnounceableTourDto(tour.Id, tour.Name));
        var client = Factory.CreateClientFor(author, "explorer");

        var tours = await client.GetFromJsonAsync<List<AnnounceableTourDto>>($"{Url}/announceable-tours", JsonOptions);

        tours.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Author_sees_only_their_own_announcements_from_the_newest_with_the_tour_name_and_the_effect()
    {
        var newest = AudienceAnnouncementSeed.SecondExplorersForestTrail;
        var oldest = AudienceAnnouncementSeed.SecondExplorersOldRailway;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var announcements = (await client.GetFromJsonAsync<PageResult<MyAnnouncementDto>>($"{Url}/mine", JsonOptions))!;

        announcements.TotalCount.Should().Be(announcements.Items.Count);
        announcements.Items.Should().BeEquivalentTo(
            [
                new MyAnnouncementDto(
                    newest.Id, newest.TourId, TourSeed.PublishedForestTrail.Name, newest.Text.Value, newest.SentAt,
                    ReceivedCount: 4, ReadCount: 3, StartedCount: 2, CompletedCount: 1),
                new MyAnnouncementDto(
                    oldest.Id, oldest.TourId, TourSeed.ArchivedOldRailway.Name, oldest.Text.Value, oldest.SentAt,
                    ReceivedCount: 1, ReadCount: 0, StartedCount: 0, CompletedCount: 0)
            ],
            options => options
                .WithStrictOrdering()
                .Using<DateTime>(time => time.Subject.Should().BeCloseTo(time.Expectation, TimeSpan.FromMilliseconds(1)))
                .WhenTypeIs<DateTime>());
    }
}
