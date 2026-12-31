using Shared.Domain.Exceptions;

namespace Games.Domain.Teams;

// The name of a team: required, not only spaces, at most 50 characters (P5).
public sealed record TeamName
{
    public const int MaxLength = 50;
    private const string HuntTeamPrefix = "Team: ";
    private const string Ellipsis = "…";

    public string Value { get; private init; }

    private TeamName()
    {
        Value = null!;
    }

    public TeamName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("A team name is required.");
        }
        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"A team name has at most {MaxLength} characters.");
        }

        Value = trimmed;
    }

    // The name of a team that formed after a group hunt. A hunt name may be longer than a team name, so
    // a name that does not fit is cut to the longest length and ends with an ellipsis.
    public static TeamName ForHunt(string huntName)
    {
        var name = HuntTeamPrefix + huntName.Trim();
        return new TeamName(name.Length <= MaxLength ? name : name[..(MaxLength - Ellipsis.Length)] + Ellipsis);
    }
}
