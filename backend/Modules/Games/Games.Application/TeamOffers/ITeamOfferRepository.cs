using Games.Domain.TeamOffers;

namespace Games.Application.TeamOffers;

public interface ITeamOfferRepository
{
    Task<TeamOffer?> GetByRunIdAsync(Guid runId);
    void Add(TeamOffer offer);
}
