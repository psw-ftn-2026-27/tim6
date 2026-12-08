using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Experiences;
using Xunit;

namespace Social.Tests.Unit.Experiences;

public class ExperiencePublisherTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly ExperiencePublisher _publisher = new();

    [Fact]
    public void An_experience_about_a_tour_the_author_has_not_purchased_is_rejected()
    {
        var act = () => Publish(hasPurchased: false, completedTourName: "Fruškogorski manastiri", existingExperience: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_experience_about_a_tour_the_author_has_not_completed_is_rejected()
    {
        var act = () => Publish(hasPurchased: true, completedTourName: null, existingExperience: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_second_experience_of_the_same_author_about_the_same_tour_is_rejected()
    {
        var existingExperience = new Experience(_authorId, _tourId, "Fruškogorski manastiri", new ExperienceContent("Prva priča.", new Rating(4), []), DateTime.UtcNow);

        var act = () => Publish(hasPurchased: true, completedTourName: "Fruškogorski manastiri", existingExperience: existingExperience);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_purchased_and_completed_tours_without_an_experience_are_open_for_writing()
    {
        var openTour = Guid.NewGuid();
        var notPurchasedTour = Guid.NewGuid();
        var writtenTour = Guid.NewGuid();
        var notCompletedTour = Guid.NewGuid();
        var completedTours = new Dictionary<Guid, string>
        {
            [openTour] = "Fruškogorski manastiri",
            [notPurchasedTour] = "Palićko jezero",
            [writtenTour] = "Bački salaši"
        };

        var tours = _publisher.ToursOpenForWriting(completedTours, [openTour, writtenTour, notCompletedTour], [writtenTour]);

        tours.Should().ContainSingle().Which.Should().Be(new KeyValuePair<Guid, string>(openTour, "Fruškogorski manastiri"));
    }

    private Experience Publish(bool hasPurchased, string? completedTourName, Experience? existingExperience)
    {
        return _publisher.Publish(_authorId, _tourId, hasPurchased, completedTourName, existingExperience,
            new ExperienceContent("Tri manastira u jednom danu.", new Rating(5), []));
    }
}
