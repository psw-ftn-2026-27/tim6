using AutoMapper;
using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.Questionnaires;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourAuthoring;

public sealed class TourAuthoringService
{
    private readonly ITourRepository _tourRepository;
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IQuestionnaireAnswerRepository _answerRepository;
    private readonly QuestionnaireResultsCalculator _resultsCalculator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPaymentApi _paymentApi;

    public TourAuthoringService(ITourRepository tourRepository, IQuestionnaireRepository questionnaireRepository,
        IQuestionnaireAnswerRepository answerRepository, QuestionnaireResultsCalculator resultsCalculator,
        IUnitOfWork unitOfWork, IMapper mapper, IPaymentApi paymentApi)
    {
        _tourRepository = tourRepository;
        _questionnaireRepository = questionnaireRepository;
        _answerRepository = answerRepository;
        _resultsCalculator = resultsCalculator;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _paymentApi = paymentApi;
    }

    public async Task<TourDto> CreateAsync(Guid authorId, CreateTourDto dto)
    {
        if (dto.QuestionnaireId is not null)
        {
            await EnsureTourSuggestedAsync(dto.QuestionnaireId.Value, authorId);
        }

        var groupSize = new RecommendedGroupSize(dto.RecommendedGroupSize.Min, dto.RecommendedGroupSize.Max);
        var demandZone = dto.DemandZone is null ? null : new DemandZone(dto.DemandZone.Row, dto.DemandZone.Column);
        var tour = new Tour(authorId, dto.Name, dto.Description, dto.Difficulty, dto.Tags, groupSize,
            dto.QuestionnaireId, demandZone);

        _tourRepository.Add(tour);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TourDto>(tour);
    }

    public async Task AddTransportTimeAsync(Guid tourId, Guid authorId, TransportTimeDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.AddTransportTime(dto.Transport, dto.Minutes);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<TourPriceDto> PublishAsync(Guid tourId, Guid authorId, PublishTourDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);
        var price = dto.Price is null ? null : new TourPrice(dto.Price.IsFree, dto.Price.Amount);

        tour.Publish(price);
        await _paymentApi.PutProductInOfferAsync(tour.Id, tour.Name, tour.AuthorId, price!.GetOfferPrice());
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TourPriceDto>(price);
    }

    public async Task ArchiveAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.Archive();
        if (tour.HasOfferProduct)
        {
            await _paymentApi.WithdrawProductFromOfferAsync(tour.Id);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ActivateAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.Activate();
        if (tour.HasOfferProduct)
        {
            await _paymentApi.ReturnProductToOfferAsync(tour.Id);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureTourSuggestedAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await _questionnaireRepository.GetByIdAsync(questionnaireId);
        if (questionnaire is null || questionnaire.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }

        var answers = await _answerRepository.GetByQuestionnaireAsync(questionnaireId);
        _resultsCalculator.Calculate(answers).SuggestTour();
    }

    private async Task<Tour> GetOwnedTourAsync(Guid tourId, Guid authorId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        return tour;
    }
}
