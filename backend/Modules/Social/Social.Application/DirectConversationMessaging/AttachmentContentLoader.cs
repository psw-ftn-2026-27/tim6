using Exploration.Contracts;
using Shared.Domain;
using Shared.Domain.Conversations;
using Social.Application.Blogs;
using Social.Application.Conversations;

namespace Social.Application.DirectConversationMessaging;

// Loads the published tours and blogs shown in a conversation: the options a user can attach and the
// cards of what is already attached. The number of queries does not depend on the number of messages.
public sealed class AttachmentContentLoader
{
    private readonly IBlogReadRepository _blogReadRepository;
    private readonly IExplorationApi _explorationApi;

    public AttachmentContentLoader(IBlogReadRepository blogReadRepository, IExplorationApi explorationApi)
    {
        _blogReadRepository = blogReadRepository;
        _explorationApi = explorationApi;
    }

    public async Task<PageResult<AttachmentOptionDto>> SearchPublishedAsync(
        MessageAttachmentType type, string nameFragment, int page, int pageSize) =>
        type switch
        {
            MessageAttachmentType.Tour => await SearchPublishedToursAsync(nameFragment, page, pageSize),
            MessageAttachmentType.Blog =>
                await _blogReadRepository.SearchPublishedByTitleAsync(nameFragment, page, pageSize),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

    public async Task<List<ChatMessageDto>> WithCardsAsync(List<ChatMessageDto> messages)
    {
        var attachments = messages.Select(message => message.Attachment).OfType<MessageAttachmentDto>().ToList();
        var tours = await GetPublishedTourCardsAsync(ReferenceIdsOf(attachments, MessageAttachmentType.Tour));
        var blogs = await GetPublishedBlogCardsAsync(ReferenceIdsOf(attachments, MessageAttachmentType.Blog));

        return messages.Select(message => message.Attachment is null
            ? message
            : message with
            {
                Attachment = (message.Attachment.Type == MessageAttachmentType.Tour ? tours : blogs)
                    .GetValueOrDefault(message.Attachment.ReferenceId, message.Attachment)
            }).ToList();
    }

    private async Task<PageResult<AttachmentOptionDto>> SearchPublishedToursAsync(
        string nameFragment, int page, int pageSize)
    {
        var found = await _explorationApi.SearchPublishedToursByNameAsync(nameFragment, page, pageSize);
        return new PageResult<AttachmentOptionDto>(
            found.Items.Select(tour => new AttachmentOptionDto(tour.TourId, tour.Name)).ToList(),
            found.TotalCount);
    }

    private async Task<Dictionary<Guid, MessageAttachmentDto>> GetPublishedTourCardsAsync(List<Guid> tourIds)
    {
        if (tourIds.Count == 0)
        {
            return [];
        }

        var cards = await _explorationApi.GetTourCardsAsync(tourIds);
        return cards.Values.Where(card => card.IsPublished).ToDictionary(
            card => card.TourId,
            card => new MessageAttachmentDto(
                MessageAttachmentType.Tour, card.TourId, true, card.Name, card.Description));
    }

    private async Task<Dictionary<Guid, MessageAttachmentDto>> GetPublishedBlogCardsAsync(List<Guid> blogIds)
    {
        if (blogIds.Count == 0)
        {
            return [];
        }

        var cards = await _blogReadRepository.GetPublishedCardsAsync(blogIds);
        return cards.ToDictionary(
            card => card.BlogId,
            card => new MessageAttachmentDto(
                MessageAttachmentType.Blog, card.BlogId, true, card.Title, card.Description));
    }

    private static List<Guid> ReferenceIdsOf(
        List<MessageAttachmentDto> attachments, MessageAttachmentType type) =>
        attachments.Where(attachment => attachment.Type == type)
            .Select(attachment => attachment.ReferenceId).Distinct().ToList();
}
