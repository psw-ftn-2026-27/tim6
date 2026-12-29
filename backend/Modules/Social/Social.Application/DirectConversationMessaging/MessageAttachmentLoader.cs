using Exploration.Contracts;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Domain.Conversations;

namespace Social.Application.DirectConversationMessaging;

// Loads the tour or the blog a user wants to attach and lets the domain decide whether it can be
// attached, so the service that sends messages does not depend on tours and blogs.
public sealed class MessageAttachmentLoader
{
    private readonly IBlogRepository _blogRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly MessageAttachmentVerifier _attachmentVerifier;

    public MessageAttachmentLoader(
        IBlogRepository blogRepository,
        IExplorationApi explorationApi,
        MessageAttachmentVerifier attachmentVerifier)
    {
        _blogRepository = blogRepository;
        _explorationApi = explorationApi;
        _attachmentVerifier = attachmentVerifier;
    }

    public Task<MessageAttachment> LoadAsync(SendAttachmentDto dto)
    {
        _attachmentVerifier.EnsureSupportedType(dto.Type);

        return dto.Type switch
        {
            MessageAttachmentType.Tour => LoadTourAsync(dto.ReferenceId),
            MessageAttachmentType.Blog => LoadBlogAsync(dto.ReferenceId),
            _ => throw new ArgumentOutOfRangeException(nameof(dto))
        };
    }

    private async Task<MessageAttachment> LoadTourAsync(Guid tourId)
    {
        var cards = await _explorationApi.GetTourCardsAsync([tourId]);
        var card = cards.GetValueOrDefault(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");

        return _attachmentVerifier.AttachTour(tourId, card.IsPublished);
    }

    private async Task<MessageAttachment> LoadBlogAsync(Guid blogId)
    {
        var blog = await _blogRepository.GetByIdAsync(blogId)
            ?? throw new NotFoundException($"Blog {blogId} does not exist.");

        return _attachmentVerifier.AttachBlog(blog);
    }
}
