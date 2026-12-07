using Exploration.Contracts;
using Payment.Contracts;
using Social.Application.Experiences;
using Social.Domain.Experiences;

namespace Social.Application.ExperienceAuthoring;

public sealed class ExperienceAuthoringQueries
{
    private readonly IExperienceReadRepository _experienceReadRepository;
    private readonly ExperiencePublisher _experiencePublisher;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;

    public ExperienceAuthoringQueries(
        IExperienceReadRepository experienceReadRepository,
        ExperiencePublisher experiencePublisher,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi)
    {
        _experienceReadRepository = experienceReadRepository;
        _experiencePublisher = experiencePublisher;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
    }

    public Task<List<MyExperienceDto>> GetMyExperiencesAsync(Guid authorId)
    {
        return _experienceReadRepository.GetByAuthorAsync(authorId);
    }

    public Task<MyExperienceStatisticsDto> GetMyExperienceStatisticsAsync(Guid authorId)
    {
        return _experienceReadRepository.GetStatisticsByAuthorAsync(authorId);
    }

    public async Task<List<TourOpenForWritingDto>> GetToursOpenForWritingAsync(Guid authorId)
    {
        var completedToursByUser = await _explorationApi.GetCompletedToursByUsersAsync([authorId]);
        var completedTours = completedToursByUser.GetValueOrDefault(authorId, [])
            .ToDictionary(tour => tour.TourId, tour => tour.Name);
        var purchasedTourIds = new List<Guid>();
        foreach (var tourId in completedTours.Keys)
        {
            if (await _paymentApi.HasPurchasedAsync(authorId, tourId))
            {
                purchasedTourIds.Add(tourId);
            }
        }
        var writtenTourIds = await _experienceReadRepository.GetTourIdsByAuthorAsync(authorId);

        return _experiencePublisher.ToursOpenForWriting(completedTours, purchasedTourIds, writtenTourIds)
            .Select(tour => new TourOpenForWritingDto(tour.Key, tour.Value))
            .ToList();
    }
}
