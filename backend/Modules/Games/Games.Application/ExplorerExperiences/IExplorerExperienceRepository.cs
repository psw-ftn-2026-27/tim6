using Games.Domain.ExplorerExperiences;

namespace Games.Application.ExplorerExperiences;

public interface IExplorerExperienceRepository
{
    Task<ExplorerExperience?> GetByTouristAsync(Guid touristId);
    void Add(ExplorerExperience experience);
}
