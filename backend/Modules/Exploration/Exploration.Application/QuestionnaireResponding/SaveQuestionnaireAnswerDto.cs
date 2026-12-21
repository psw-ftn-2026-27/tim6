using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.QuestionnaireResponding;

public sealed record SaveQuestionnaireAnswerDto(
    List<TourDifficulty> Difficulties,
    List<string> Tags,
    LocationDto Location,
    TransportMode? Transport);
