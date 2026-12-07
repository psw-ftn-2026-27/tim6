using Exploration.Application.QuestionnaireAnswers;
using Exploration.Domain.QuestionnaireAnswers;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.QuestionnaireAnswers;

internal sealed class QuestionnaireAnswerRepository : IQuestionnaireAnswerRepository
{
    private readonly ExplorationDbContext _dbContext;

    public QuestionnaireAnswerRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(Guid questionnaireId, Guid touristId)
    {
        return _dbContext.QuestionnaireAnswers.AnyAsync(answer =>
            answer.QuestionnaireId == questionnaireId && answer.TouristId == touristId);
    }

    public void Add(QuestionnaireAnswer answer)
    {
        _dbContext.QuestionnaireAnswers.Add(answer);
    }
}
