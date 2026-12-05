using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.Questionnaires;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Questionnaires;

internal sealed class QuestionnaireReadRepository : IQuestionnaireReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public QuestionnaireReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<QuestionnaireDto>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.Questionnaires
            .Where(questionnaire => questionnaire.AuthorId == authorId)
            .Select(questionnaire => new QuestionnaireDto(
                questionnaire.Id,
                questionnaire.Name,
                questionnaire.Description,
                questionnaire.Status))
            .ToListAsync();
    }
}
