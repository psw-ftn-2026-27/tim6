using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.QuestionnaireResponding;
using Exploration.Application.Questionnaires;
using Exploration.Domain.Questionnaires;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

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

    public Task<QuestionnaireDto?> GetOwnedAsync(Guid questionnaireId, Guid authorId)
    {
        return _dbContext.Questionnaires
            .Where(questionnaire => questionnaire.Id == questionnaireId && questionnaire.AuthorId == authorId)
            .Select(questionnaire => new QuestionnaireDto(
                questionnaire.Id,
                questionnaire.Name,
                questionnaire.Description,
                questionnaire.Status))
            .FirstOrDefaultAsync();
    }

    public async Task<PageResult<PublishedQuestionnaireDto>> GetPublishedAsync(Guid touristId, int page, int pageSize)
    {
        var published = _dbContext.Questionnaires
            .Where(questionnaire => questionnaire.Status == QuestionnaireStatus.Published)
            .OrderBy(questionnaire => questionnaire.Name)
            .ThenBy(questionnaire => questionnaire.Id);

        var totalCount = await published.CountAsync();
        var items = await published
            .Select(questionnaire => new PublishedQuestionnaireDto(
                questionnaire.Id,
                questionnaire.Name,
                _dbContext.QuestionnaireAnswers.Any(answer =>
                    answer.QuestionnaireId == questionnaire.Id && answer.TouristId == touristId)))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<PublishedQuestionnaireDto>(items, totalCount);
    }

    public Task<OpenQuestionnaireDto?> GetPublishedByIdAsync(Guid questionnaireId)
    {
        return _dbContext.Questionnaires
            .Where(questionnaire => questionnaire.Id == questionnaireId && questionnaire.Status == QuestionnaireStatus.Published)
            .Select(questionnaire => new OpenQuestionnaireDto(
                questionnaire.Id,
                questionnaire.Name,
                questionnaire.Description,
                null))
            .FirstOrDefaultAsync();
    }
}
