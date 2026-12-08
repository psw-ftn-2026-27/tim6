using Social.Application.CompanionRecommendations;
using Social.Application.ExperienceAuthoring;
using Social.Application.ExperienceReading;

namespace Social.Application.Experiences;

public interface IExperienceReadRepository
{
    Task<ExperienceDto?> GetByIdAsync(Guid id);
    Task<List<MyExperienceDto>> GetByAuthorAsync(Guid authorId);
    Task<MyExperienceStatisticsDto> GetStatisticsByAuthorAsync(Guid authorId);
    Task<List<Guid>> GetTourIdsByAuthorAsync(Guid authorId);
    Task<Dictionary<Guid, LatestExperienceDto>> GetLatestByAuthorsAsync(List<Guid> authorIds);
}
