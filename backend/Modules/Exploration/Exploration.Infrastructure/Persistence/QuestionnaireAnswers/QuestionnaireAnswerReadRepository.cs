using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.QuestionnaireResponding;
using Exploration.Application.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.QuestionnaireAnswers;

internal sealed class QuestionnaireAnswerReadRepository : IQuestionnaireAnswerReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public QuestionnaireAnswerReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<QuestionnaireAnswerDto?> GetAsync(Guid questionnaireId, Guid touristId)
    {
        return _dbContext.QuestionnaireAnswers
            .Where(answer => answer.QuestionnaireId == questionnaireId && answer.TouristId == touristId)
            .Select(answer => new QuestionnaireAnswerDto(
                answer.Difficulties,
                answer.Tags,
                new LocationDto(answer.Location.Latitude, answer.Location.Longitude),
                answer.Transport))
            .FirstOrDefaultAsync();
    }

    public Task<List<SubmittedAnswerDto>> GetByQuestionnaireAsync(Guid questionnaireId)
    {
        return _dbContext.QuestionnaireAnswers
            .Where(answer => answer.QuestionnaireId == questionnaireId)
            .OrderBy(answer => answer.SubmittedAt)
            .Select(answer => new SubmittedAnswerDto(
                answer.Difficulties,
                answer.Tags,
                new LocationDto(answer.Location.Latitude, answer.Location.Longitude),
                answer.Transport,
                answer.SubmittedAt))
            .ToListAsync();
    }
}
