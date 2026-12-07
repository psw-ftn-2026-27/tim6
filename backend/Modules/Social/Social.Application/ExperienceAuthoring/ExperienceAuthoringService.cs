using Exploration.Contracts;
using Payment.Contracts;
using Social.Application.Experiences;
using Social.Domain.Experiences;

namespace Social.Application.ExperienceAuthoring;

public sealed class ExperienceAuthoringService
{
    private readonly IExperienceRepository _experienceRepository;
    private readonly ExperiencePublisher _experiencePublisher;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;
    private readonly IUnitOfWork _unitOfWork;

    public ExperienceAuthoringService(
        IExperienceRepository experienceRepository,
        ExperiencePublisher experiencePublisher,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi,
        IUnitOfWork unitOfWork)
    {
        _experienceRepository = experienceRepository;
        _experiencePublisher = experiencePublisher;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> PublishExperienceAsync(Guid authorId, PublishExperienceDto dto)
    {
        var hasPurchased = await _paymentApi.HasPurchasedAsync(authorId, dto.TourId);
        var completedTours = await _explorationApi.GetCompletedToursByUsersAsync([authorId]);
        var completedTourName = completedTours.GetValueOrDefault(authorId, [])
            .FirstOrDefault(tour => tour.TourId == dto.TourId)?.Name;
        var existingExperience = await _experienceRepository.GetByAuthorAndTourAsync(authorId, dto.TourId);
        var moments = dto.Moments
            .Select(moment => new ExperienceMoment(moment.Image, moment.Description))
            .ToList();
        var content = new ExperienceContent(dto.Story, new Rating(dto.Rating), moments);

        var experience = _experiencePublisher.Publish(
            authorId, dto.TourId, hasPurchased, completedTourName, existingExperience, content);
        _experienceRepository.Add(experience);
        await _unitOfWork.SaveChangesAsync();

        return experience.Id;
    }
}
