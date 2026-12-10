using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourReviews;

public sealed class TourReview : AggregateRoot
{
    private const int MaximumImageCount = 5;

    public Guid TourId { get; private set; }
    public Guid TouristId { get; private set; }
    public Rating Rating { get; private set; }
    public string Comment { get; private set; }
    public List<string> Images { get; private set; }
    public double CompletionPercentage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    private TourReview()
    {
        Rating = null!;
        Comment = null!;
        Images = null!;
    }

    public TourReview(Guid tourId, Guid touristId, int rating, string comment, List<string> images, double completionPercentage,
        DateTime createdAt)
        : base(Guid.NewGuid())
    {
        EnsureValidContent(comment, images);

        TourId = tourId;
        TouristId = touristId;
        Rating = new Rating(rating);
        Comment = comment;
        Images = images;
        CompletionPercentage = completionPercentage;
        CreatedAt = createdAt;
    }

    public void Edit(int rating, string comment, List<string> images, DateTime now)
    {
        EnsureValidContent(comment, images);

        Rating = new Rating(rating);
        Comment = comment;
        Images = images;
        LastModifiedAt = now;
    }

    private static void EnsureValidContent(string comment, List<string> images)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new DomainException("A review requires a comment.");
        }
        if (images is null)
        {
            throw new DomainException("A review requires a list of images, which may be empty.");
        }
        if (images.Count > MaximumImageCount)
        {
            throw new DomainException($"A review can have at most {MaximumImageCount} images.");
        }
        if (images.Any(string.IsNullOrWhiteSpace))
        {
            throw new DomainException("A review image requires a reference.");
        }
    }
}
