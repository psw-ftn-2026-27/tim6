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

    public Task<QuestionnaireAnswer?> GetAsync(Guid questionnaireId, Guid touristId)
    {
        return _dbContext.QuestionnaireAnswers.FirstOrDefaultAsync(answer =>
            answer.QuestionnaireId == questionnaireId && answer.TouristId == touristId);
    }

    public Task<List<QuestionnaireAnswer>> GetByQuestionnaireAsync(Guid questionnaireId)
    {
        return _dbContext.QuestionnaireAnswers
            .Where(answer => answer.QuestionnaireId == questionnaireId)
            .ToListAsync();
    }

    public void Add(QuestionnaireAnswer answer)
    {
        _dbContext.QuestionnaireAnswers.Add(answer);
    }

    public void Remove(QuestionnaireAnswer answer)
    {
        _dbContext.QuestionnaireAnswers.Remove(answer);
    }
}
