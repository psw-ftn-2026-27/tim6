using Exploration.Domain.Questionnaires;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record QuestionnaireResultsDto(
    Guid Id,
    string Name,
    string Description,
    QuestionnaireStatus Status,
    int AnswerCount,
    List<DifficultyVoteDto> DifficultyVotes,
    List<TagVoteDto> TagVotes,
    List<TransportVoteDto> TransportVotes,
    int WithoutTransportCount,
    MostRequestedAreaDto? MostRequestedArea,
    TourSuggestionDto? TourSuggestion,
    List<SubmittedAnswerDto> Answers);
