using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record SubmittedAnswerDto(
    List<TourDifficulty> Difficulties,
    List<string> Tags,
    LocationDto Location,
    TransportMode? Transport,
    DateTime SubmittedAt);
