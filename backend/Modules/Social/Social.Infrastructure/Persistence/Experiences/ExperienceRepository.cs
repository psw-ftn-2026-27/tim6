using Microsoft.EntityFrameworkCore;
using Social.Application.Experiences;
using Social.Domain.Experiences;

namespace Social.Infrastructure.Persistence.Experiences;

internal sealed class ExperienceRepository : IExperienceRepository
{
    private readonly SocialDbContext _dbContext;

    public ExperienceRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Experience?> GetByAuthorAndTourAsync(Guid authorId, Guid tourId)
    {
        return _dbContext.Experiences.FirstOrDefaultAsync(experience =>
            experience.AuthorId == authorId && experience.TourId == tourId);
    }

    public void Add(Experience experience)
    {
        _dbContext.Experiences.Add(experience);
    }
}
