using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.QuestionnaireResponding;
using Shared.Domain;

namespace Exploration.Application.Questionnaires;

public interface IQuestionnaireReadRepository
{
    Task<List<QuestionnaireDto>> GetByAuthorAsync(Guid authorId);
    Task<QuestionnaireDto?> GetOwnedAsync(Guid questionnaireId, Guid authorId);
    Task<PageResult<PublishedQuestionnaireDto>> GetPublishedAsync(Guid touristId, int page, int pageSize);
    Task<OpenQuestionnaireDto?> GetPublishedByIdAsync(Guid questionnaireId);
}
