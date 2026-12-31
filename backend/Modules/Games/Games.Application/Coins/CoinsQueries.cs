using Games.Application.ChallengeProgresses;
using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Domain.CoinAccounts;
using Shared.Domain;

namespace Games.Application.Coins;

public sealed class CoinsQueries
{
    private readonly ICoinAccountRepository _accountRepository;
    private readonly ICoinAccountReadRepository _accountReadRepository;
    private readonly IExplorerExperienceReadRepository _experienceReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;

    public CoinsQueries(
        ICoinAccountRepository accountRepository,
        ICoinAccountReadRepository accountReadRepository,
        IExplorerExperienceReadRepository experienceReadRepository,
        IChallengeProgressReadRepository progressReadRepository)
    {
        _accountRepository = accountRepository;
        _accountReadRepository = accountReadRepository;
        _experienceReadRepository = experienceReadRepository;
        _progressReadRepository = progressReadRepository;
    }

    public async Task<CoinBalanceDto> GetMyBalanceAsync(Guid touristId)
    {
        var account = await _accountRepository.GetByTouristAsync(touristId)
            ?? await PreviewStartingAccountAsync(touristId);
        return new CoinBalanceDto(account.Balance());
    }

    // Only the tourist's own changes, the newest first (P8).
    public async Task<PageResult<CoinChangeDto>> GetMyHistoryAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await _accountReadRepository.GetHistoryAsync(touristId, page, pageSize)
            ?? await PreviewStartingHistoryAsync(touristId, page, pageSize);
    }

    private async Task<PageResult<CoinChangeDto>> PreviewStartingHistoryAsync(Guid touristId, int page, int pageSize)
    {
        var account = await PreviewStartingAccountAsync(touristId);
        var items = account.Changes
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(change => new CoinChangeDto(change.Amount, change.Reason.Kind, change.Reason.Name, change.OccurredAt))
            .ToList();
        return new PageResult<CoinChangeDto>(items, account.Changes.Count);
    }

    // What the account of a tourist who has none yet will start from (P4). It is only read here and
    // never stored; the account is created with the next award or spending. The total XP is read as for
    // the level: without a recorded total it is the sum of the XP earned on challenges.
    private async Task<CoinAccount> PreviewStartingAccountAsync(Guid touristId)
    {
        var totalXp = await _experienceReadRepository.GetTotalXpAsync(touristId)
            ?? await _progressReadRepository.GetTotalEarnedXpAsync(touristId);
        return new CoinAccount(touristId, totalXp);
    }
}
