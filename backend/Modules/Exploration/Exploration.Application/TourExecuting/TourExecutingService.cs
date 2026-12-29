using Exploration.Application.RecordedPositions;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecuting;

public sealed class TourExecutingService
{
    private readonly ITourExecutionRepository _executionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IRecordedPositionRepository _positionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly TourStarter _tourStarter;
    private readonly TourResumer _tourResumer;
    private readonly TourProgressTracker _progressTracker;
    private readonly IUnitOfWork _unitOfWork;

    public TourExecutingService(
        ITourExecutionRepository executionRepository,
        ITourRepository tourRepository,
        IRecordedPositionRepository positionRepository,
        IPaymentApi paymentApi,
        TourStarter tourStarter,
        TourResumer tourResumer,
        TourProgressTracker progressTracker,
        IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _tourRepository = tourRepository;
        _positionRepository = positionRepository;
        _paymentApi = paymentApi;
        _tourStarter = tourStarter;
        _tourResumer = tourResumer;
        _progressTracker = progressTracker;
        _unitOfWork = unitOfWork;
    }

    public async Task StartAsync(Guid touristId, StartTourDto dto)
    {
        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, dto.TourId);
        var tour = await _tourRepository.GetByIdAsync(dto.TourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {dto.TourId} does not exist.");
        }
        var activeExecution = await _executionRepository.GetActiveByTouristIdAsync(touristId);
        var position = new Location(dto.Position.Latitude, dto.Position.Longitude);

        var execution = _tourStarter.Start(tour, activeExecution, isPurchased, touristId, position);
        if (execution != activeExecution)
        {
            _executionRepository.Add(execution);
            // A copy, because EF tracks one owned object under one owner only.
            _positionRepository.Add(new RecordedPosition(execution.Id, execution.StartPosition with { }, DateTime.UtcNow, execution.CurrentSegment));
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ResumeAsync(Guid touristId, Guid tourId, LocationDto position)
    {
        var latestExecution = await _executionRepository.GetLatestAsync(touristId, tourId);
        if (latestExecution is null)
        {
            throw new NotFoundException($"Tour {tourId} has no execution to resume.");
        }
        var activeExecution = await _executionRepository.GetActiveByTouristIdAsync(touristId);
        var location = new Location(position.Latitude, position.Longitude);
        var now = DateTime.UtcNow;

        _tourResumer.Resume(latestExecution, activeExecution, now);
        _positionRepository.Add(new RecordedPosition(latestExecution.Id, location, now, latestExecution.CurrentSegment));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AbandonAsync(Guid touristId, Guid tourId)
    {
        var execution = await _executionRepository.GetActiveByTouristIdAsync(touristId);
        if (execution is null || execution.TourId != tourId)
        {
            throw new NotFoundException("This tour is no longer active");
        }

        execution.Abandon();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReportPositionAsync(Guid touristId, Guid tourId, LocationDto position)
    {
        var execution = await _executionRepository.GetActiveByTouristIdAsync(touristId);
        if (execution is null || execution.TourId != tourId)
        {
            throw new NotFoundException("This tour is no longer active");
        }
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var location = new Location(position.Latitude, position.Longitude);
        _progressTracker.ReportPosition(execution, tour, location);
        _positionRepository.Add(new RecordedPosition(execution.Id, location, DateTime.UtcNow, execution.CurrentSegment));
        await _unitOfWork.SaveChangesAsync();
    }
}
