using Shared.Domain.Exceptions;

namespace Social.Domain.Experiences;

public sealed class ExperiencePublisher
{
    public Experience Publish(
        Guid authorId,
        Guid tourId,
        bool hasPurchased,
        string? completedTourName,
        Experience? existingExperience,
        string story,
        Rating rating,
        List<ExperienceMoment> moments)
    {
        if (!hasPurchased)
        {
            throw new DomainException("An experience can be written only about a purchased tour.");
        }
        if (completedTourName is null)
        {
            throw new DomainException("An experience can be written only about a completed tour.");
        }
        if (existingExperience is not null)
        {
            throw new DomainException("An experience about this tour has already been written.");
        }

        return new Experience(authorId, tourId, completedTourName, story, rating, moments);
    }

    public Dictionary<Guid, string> ToursOpenForWriting(
        Dictionary<Guid, string> completedTours,
        List<Guid> purchasedTourIds,
        List<Guid> writtenTourIds)
    {
        return completedTours
            .Where(tour => purchasedTourIds.Contains(tour.Key) && !writtenTourIds.Contains(tour.Key))
            .ToDictionary(tour => tour.Key, tour => tour.Value);
    }
}
