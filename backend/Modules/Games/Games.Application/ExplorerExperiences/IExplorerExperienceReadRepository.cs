namespace Games.Application.ExplorerExperiences;

public interface IExplorerExperienceReadRepository
{
    // Null for a tourist who has not earned XP since levels were introduced.
    Task<int?> GetTotalXpAsync(Guid touristId);
}
