using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.SpotBankEntries;
using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;
using Shared.Contracts.Notifications;
using Shared.Domain.Exceptions;

namespace Games.Application.SpotSuggestionReviewing;

public sealed class SpotSuggestionReviewingService
{
    // Registered by the module's infrastructure under the same names.
    public const string ApprovedNotificationType = "games.spot-suggestion-approved";
    public const string RejectedNotificationType = "games.spot-suggestion-rejected";

    private readonly ISpotSuggestionRepository _suggestionRepository;
    private readonly ISpotBankEntryRepository _bankEntryRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly SuggestionReviewer _reviewer;
    private readonly INotificationApi _notificationApi;
    private readonly IUnitOfWork _unitOfWork;

    public SpotSuggestionReviewingService(
        ISpotSuggestionRepository suggestionRepository,
        ISpotBankEntryRepository bankEntryRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        SuggestionReviewer reviewer,
        INotificationApi notificationApi,
        IUnitOfWork unitOfWork)
    {
        _suggestionRepository = suggestionRepository;
        _bankEntryRepository = bankEntryRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _reviewer = reviewer;
        _notificationApi = notificationApi;
        _unitOfWork = unitOfWork;
    }

    // The author hears about the decision only once it is saved; the notification is sent outside
    // the module's transaction, so a failed send leaves a saved decision without a notification.
    public async Task ApproveAsync(Guid suggestionId)
    {
        var suggestion = await GetSuggestionAsync(suggestionId);
        var authorExperience = await _experienceLoader.LoadOrStartAsync(suggestion.AuthorId);
        var authorAccount = await _accountLoader.LoadOrStartAsync(authorExperience);

        var bankEntry = _reviewer.Approve(suggestion, authorExperience, authorAccount, DateTime.UtcNow);
        _bankEntryRepository.Add(bankEntry);
        await _unitOfWork.SaveChangesAsync();

        await NotifyApprovedAsync(suggestion);
    }

    public async Task RejectAsync(Guid suggestionId, RejectSpotSuggestionDto rejection)
    {
        var suggestion = await GetSuggestionAsync(suggestionId);

        suggestion.Reject(rejection.Reason);
        await _unitOfWork.SaveChangesAsync();

        await NotifyRejectedAsync(suggestion);
    }

    // A withdrawn suggestion is deleted, so it is reported as missing like one that never existed.
    private async Task<SpotSuggestion> GetSuggestionAsync(Guid suggestionId)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(suggestionId);
        if (suggestion is null)
        {
            throw new NotFoundException($"Spot suggestion {suggestionId} does not exist.");
        }
        return suggestion;
    }

    private Task NotifyApprovedAsync(SpotSuggestion suggestion) => _notificationApi.SendAsync(
        new SendNotificationDto(
            RecipientId: suggestion.AuthorId,
            Type: ApprovedNotificationType,
            Title: "Spot suggestion approved",
            Text: $"Your suggestion \"{suggestion.Name}\" was approved and you earned "
                + $"{suggestion.ApprovalAward!.Amount} XP and {suggestion.ApprovalAward.Coins} Game coins.",
            EntityId: suggestion.Id));

    private Task NotifyRejectedAsync(SpotSuggestion suggestion) => _notificationApi.SendAsync(
        new SendNotificationDto(
            RecipientId: suggestion.AuthorId,
            Type: RejectedNotificationType,
            Title: "Spot suggestion rejected",
            Text: $"Your suggestion \"{suggestion.Name}\" was rejected: {suggestion.RejectionReason}",
            EntityId: suggestion.Id));
}
