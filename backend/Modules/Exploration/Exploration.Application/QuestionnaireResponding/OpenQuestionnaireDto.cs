namespace Exploration.Application.QuestionnaireResponding;

public sealed record OpenQuestionnaireDto(Guid Id, string Name, string Description, QuestionnaireAnswerDto? Answer);
