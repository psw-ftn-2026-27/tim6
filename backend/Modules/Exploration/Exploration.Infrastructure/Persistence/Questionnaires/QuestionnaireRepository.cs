using Exploration.Application.Questionnaires;
using Exploration.Domain.Questionnaires;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Questionnaires;

internal sealed class QuestionnaireRepository : IQuestionnaireRepository
{
    private readonly ExplorationDbContext _dbContext;

    public QuestionnaireRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Questionnaire?> GetByIdAsync(Guid id)
    {
        return _dbContext.Questionnaires.FirstOrDefaultAsync(questionnaire => questionnaire.Id == id);
    }

    public void Add(Questionnaire questionnaire)
    {
        _dbContext.Questionnaires.Add(questionnaire);
    }

    public void Remove(Questionnaire questionnaire)
    {
        _dbContext.Questionnaires.Remove(questionnaire);
    }
}
