using Exploration.Application.Tours;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record MostRequestedAreaDto(LocationDto Center, int AnswerCount);
