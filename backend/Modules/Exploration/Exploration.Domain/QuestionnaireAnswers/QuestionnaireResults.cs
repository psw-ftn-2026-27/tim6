namespace Exploration.Domain.QuestionnaireAnswers;

public sealed record QuestionnaireResults(
    List<DifficultyVote> DifficultyVotes,
    List<TagVote> TagVotes,
    List<TransportVote> TransportVotes,
    int WithoutTransportCount,
    MostRequestedArea? MostRequestedArea);
