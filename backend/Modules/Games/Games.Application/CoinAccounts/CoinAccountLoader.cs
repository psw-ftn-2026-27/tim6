using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;

namespace Games.Application.CoinAccounts;

// The one place a command gets the explorer's coin account before awarding them or
// spending their coins. Every such command needs the same step, so it lives here instead of being
// repeated in each service.
public sealed class CoinAccountLoader
{
    private readonly ICoinAccountRepository _accountRepository;

    public CoinAccountLoader(ICoinAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    // Called before the award or the spending: a new account starts from the total XP the explorer
    // has at this moment, so an award is not counted twice (P4). The new account is added to the
    // repository and saved with the command, so a command calls this once per explorer.
    public async Task<CoinAccount> LoadOrStartAsync(ExplorerExperience experience)
    {
        var account = await _accountRepository.GetByTouristAsync(experience.TouristId);
        if (account is not null)
        {
            return account;
        }

        account = new CoinAccount(experience.TouristId, experience.TotalXp);
        _accountRepository.Add(account);
        return account;
    }
}
