using Games.Application.TeamOffers;
using Games.Domain.TeamOffers;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TeamOffers;

internal sealed class TeamOfferRepository : ITeamOfferRepository
{
    private readonly GamesDbContext _dbContext;

    public TeamOfferRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TeamOffer?> GetByRunIdAsync(Guid runId)
    {
        return _dbContext.TeamOffers.FirstOrDefaultAsync(offer => offer.RunId == runId);
    }

    public void Add(TeamOffer offer)
    {
        _dbContext.TeamOffers.Add(offer);
    }
}
