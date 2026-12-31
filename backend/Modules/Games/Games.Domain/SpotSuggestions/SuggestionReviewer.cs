using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotBankEntries;

namespace Games.Domain.SpotSuggestions;

// Approving changes the suggestion, the author's total XP and coins and the spot bank, so the step
// that keeps them together lives here (P1, P3, P4).
public sealed class SuggestionReviewer
{
    public const int ApprovalXp = 50;

    public SpotBankEntry Approve(SpotSuggestion suggestion, ExplorerExperience authorExperience, CoinAccount authorAccount,
        DateTime now)
    {
        var award = authorExperience.Award(ApprovalXp);
        suggestion.Approve(award);
        authorAccount.Earn(award, new CoinReason(CoinReasonKind.ApprovedSpot, suggestion.Name), now);
        return new SpotBankEntry(suggestion, now);
    }
}
