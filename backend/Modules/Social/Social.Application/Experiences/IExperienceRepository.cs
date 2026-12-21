using Social.Domain.Experiences;

namespace Social.Application.Experiences;

public interface IExperienceRepository
{
    Task<Experience?> GetByAuthorAndTourAsync(Guid authorId, Guid tourId);
    void Add(Experience experience);
}
