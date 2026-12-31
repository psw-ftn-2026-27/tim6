using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Application.TeamOffers;
using Games.Application.Teams;
using Games.Domain.GroupHuntRuns;
using Games.Domain.TeamOffers;
using Shared.Domain.Exceptions;

namespace Games.Application.TeamForming;

public sealed class TeamFormingService
{
    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;
    private readonly ITeamOfferRepository _offerRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly TeamFormer _former;
    private readonly IUnitOfWork _unitOfWork;

    public TeamFormingService(
        IGroupHuntRunRepository runRepository,
        IGroupHuntReadRepository huntReadRepository,
        ITeamOfferRepository offerRepository,
        ITeamRepository teamRepository,
        TeamFormer former,
        IUnitOfWork unitOfWork)
    {
        _runRepository = runRepository;
        _huntReadRepository = huntReadRepository;
        _offerRepository = offerRepository;
        _teamRepository = teamRepository;
        _former = former;
        _unitOfWork = unitOfWork;
    }

    // "Stay a team". The teams of everyone who accepted, the explorer included, are loaded at once, so
    // TeamFormer decides whether a team forms (P2, P3, P4). The offer, a formed team and a joined team
    // are saved together.
    public async Task AcceptAsync(Guid runId, Guid touristId)
    {
        var offer = await _offerRepository.GetByRunIdAsync(runId) ?? await MakeOfferAsync(runId);
        var teams = await _teamRepository.GetWithAnyMemberAsync([.. offer.AcceptorIds(), touristId]);

        var formed = _former.Accept(offer, teams, touristId, DateTime.UtcNow);
        if (formed is not null)
        {
            _teamRepository.Add(formed);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    // The first acceptance makes the offer, saved with the command. Its run is unique, so a second first
    // acceptance at the same moment fails instead of making another offer.
    private async Task<TeamOffer> MakeOfferAsync(Guid runId)
    {
        var run = await LoadRunAsync(runId);
        var hunt = await _huntReadRepository.GetForRunAsync(run.HuntId)
            ?? throw new NotFoundException($"Group hunt {run.HuntId} does not exist.");

        var offer = new TeamOffer(run, hunt.Name);
        _offerRepository.Add(offer);
        return offer;
    }

    private async Task<GroupHuntRun> LoadRunAsync(Guid runId)
    {
        return await _runRepository.GetByIdAsync(runId)
            ?? throw new NotFoundException($"Group hunt run {runId} does not exist.");
    }
}
