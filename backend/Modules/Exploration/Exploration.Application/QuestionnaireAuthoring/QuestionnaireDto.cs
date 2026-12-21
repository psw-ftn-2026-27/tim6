using Exploration.Domain.Questionnaires;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record QuestionnaireDto(Guid Id, string Name, string Description, QuestionnaireStatus Status);
