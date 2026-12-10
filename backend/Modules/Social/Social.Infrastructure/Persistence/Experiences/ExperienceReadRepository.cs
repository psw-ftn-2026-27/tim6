using Microsoft.EntityFrameworkCore;
using Social.Application.CompanionRecommendations;
using Social.Application.ExperienceAuthoring;
using Social.Application.ExperienceReading;
using Social.Application.Experiences;
using Social.Domain.Experiences;

namespace Social.Infrastructure.Persistence.Experiences;

internal sealed class ExperienceReadRepository : IExperienceReadRepository
{
    private readonly SocialDbContext _dbContext;

    public ExperienceReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ExperienceDto?> GetByIdAsync(Guid id)
    {
        return _dbContext.Experiences
            .Where(experience => experience.Id == id)
            .Select(experience => new ExperienceDto(
                experience.Id,
                experience.TourId,
                experience.TourName,
                experience.Story,
                experience.Rating.Value,
                experience.Moments
                    .Select(moment => new ExperienceMomentDto(moment.Image, moment.Description))
                    .ToList(),
                experience.CreatedAt))
            .FirstOrDefaultAsync();
    }

    public Task<List<MyExperienceDto>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.Experiences
            .Where(experience => experience.AuthorId == authorId)
            .OrderByDescending(experience => experience.CreatedAt)
            .Select(experience => new MyExperienceDto(
                experience.Id,
                experience.TourName,
                experience.Rating.Value,
                experience.CreatedAt))
            .ToListAsync();
    }

    public async Task<MyExperienceStatisticsDto> GetStatisticsByAuthorAsync(Guid authorId)
    {
        var experiences = await _dbContext.Experiences
            .Where(experience => experience.AuthorId == authorId)
            .OrderByDescending(experience => experience.Rating.Value)
            .ThenByDescending(experience => experience.CreatedAt)
            .Select(experience => new
            {
                experience.TourName,
                Rating = experience.Rating.Value,
                MomentCount = experience.Moments.Count
            })
            .ToListAsync();

        return new MyExperienceStatisticsDto(
            experiences.Count,
            experiences.Sum(experience => experience.MomentCount),
            experiences.Count == 0 ? null : experiences.Average(experience => experience.Rating),
            experiences.FirstOrDefault()?.TourName,
            CountByRating(experiences.Select(experience => experience.Rating)));
    }

    private static List<RatingCountDto> CountByRating(IEnumerable<int> ratings)
    {
        return Enumerable.Range(Rating.Min, Rating.Max - Rating.Min + 1)
            .Select(rating => new RatingCountDto(rating, ratings.Count(value => value == rating)))
            .ToList();
    }

    public Task<List<Guid>> GetTourIdsByAuthorAsync(Guid authorId)
    {
        return _dbContext.Experiences
            .Where(experience => experience.AuthorId == authorId)
            .Select(experience => experience.TourId)
            .ToListAsync();
    }

    public Task<Dictionary<Guid, LatestExperienceDto>> GetLatestByAuthorsAsync(List<Guid> authorIds)
    {
        return _dbContext.Experiences
            .Where(experience => authorIds.Contains(experience.AuthorId))
            .GroupBy(experience => experience.AuthorId)
            .Select(group => group
                .OrderByDescending(experience => experience.CreatedAt)
                .ThenByDescending(experience => experience.Id)
                .Select(experience => new
                {
                    experience.AuthorId,
                    Latest = new LatestExperienceDto(experience.Id, experience.TourName, experience.Rating.Value)
                })
                .First())
            .ToDictionaryAsync(latest => latest.AuthorId, latest => latest.Latest);
    }
}
