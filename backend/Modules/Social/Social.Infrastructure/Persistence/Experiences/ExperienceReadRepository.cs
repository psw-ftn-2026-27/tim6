using Microsoft.EntityFrameworkCore;
using Social.Application.ExperienceAuthoring;
using Social.Application.ExperienceReading;
using Social.Application.Experiences;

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

    public Task<List<Guid>> GetTourIdsByAuthorAsync(Guid authorId)
    {
        return _dbContext.Experiences
            .Where(experience => experience.AuthorId == authorId)
            .Select(experience => experience.TourId)
            .ToListAsync();
    }
}
