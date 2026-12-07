using Microsoft.EntityFrameworkCore;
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

        var ratingDistribution = Enumerable.Range(Rating.Min, Rating.Max - Rating.Min + 1)
            .Select(rating => new RatingCountDto(
                rating,
                experiences.Count(experience => experience.Rating == rating)))
            .ToList();

        return new MyExperienceStatisticsDto(
            experiences.Count,
            experiences.Sum(experience => experience.MomentCount),
            experiences.Count == 0 ? null : experiences.Average(experience => experience.Rating),
            experiences.FirstOrDefault()?.TourName,
            ratingDistribution);
    }

    public Task<List<Guid>> GetTourIdsByAuthorAsync(Guid authorId)
    {
        return _dbContext.Experiences
            .Where(experience => experience.AuthorId == authorId)
            .Select(experience => experience.TourId)
            .ToListAsync();
    }
}
