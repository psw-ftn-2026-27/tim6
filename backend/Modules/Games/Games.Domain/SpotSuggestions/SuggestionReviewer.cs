using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotBankEntries;

namespace Games.Domain.SpotSuggestions;

// Approving changes the suggestion, the author's total XP and the spot bank, so the step that
// keeps the three together lives here (P1, P3, P4).
public sealed class SuggestionReviewer
{
    public const int ApprovalXp = 50;

    public SpotBankEntry Approve(SpotSuggestion suggestion, ExplorerExperience authorExperience, DateTime now)
    {
        var award = authorExperience.Award(ApprovalXp);
        suggestion.Approve(award);
        return new SpotBankEntry(suggestion, now);
    }
}
