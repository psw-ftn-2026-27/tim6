namespace Social.Application.ActivityPlanning;

// Exactly one of Tour and Location is set.
public sealed record ActivityProposalDto(
    Guid Id,
    Guid ProposerId,
    string? ProposerEmail,
    ProposedTourDto? Tour,
    ProposedLocationDto? Location,
    int VoteCount,
    bool HasMyVote);
