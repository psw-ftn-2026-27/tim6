using Exploration.Domain.Tours;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed record MostRequestedArea(Location Center, int AnswerCount);
