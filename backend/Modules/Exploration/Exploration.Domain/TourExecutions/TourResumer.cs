using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

public sealed class TourResumer
{
    public void Resume(TourExecution latestExecution, TourExecution? activeExecution, DateTime now)
    {
        if (activeExecution is not null && activeExecution.Id != latestExecution.Id)
        {
            throw new DomainException("You already have an active tour. Finish or abandon it before resuming this one.");
        }

        latestExecution.Resume(now, isLatestForTour: true);
    }
}
