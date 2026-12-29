using Social.Domain.Experiences;

namespace Social.Application.Experiences;

public interface IExperienceRepository
{
    Task<Experience?> GetByAuthorAndTourAsync(Guid authorId, Guid tourId);
    Task<List<Experience>> GetByAuthorsAsync(List<Guid> authorIds);
    void Add(Experience experience);
}
