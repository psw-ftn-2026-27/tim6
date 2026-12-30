using Shared.Domain.Conversations;

namespace Social.Application.Conversations;

public sealed record ConversationParticipantDto(
    Guid UserId, string? UserEmail, ConversationRole Role, DateTime? MutedUntil,
    bool IsPermanentlyMuted);

public sealed record ConversationDto(
    Guid Id, string ContextType, Guid? ContextId, List<ConversationParticipantDto> Participants,
    DateTime CreatedAt, bool CanMessage);

public sealed record ConversationSummaryDto(
    Guid Id, Guid OtherParticipantId, string? OtherParticipantEmail, string? LastMessageContent,
    DateTime LastMessageAt, bool IsLastMessageDeleted, int UnreadCount);

public sealed record ChatMessageDto(
    Guid Id, Guid ConversationId, Guid AuthorId, string? Content, DateTime CreatedAt,
    bool IsDeleted, DateTime? DeletedAt, bool IsRead, bool IsEdited, MessageAttachmentDto? Attachment);

/// <summary>
/// The name and description are null when the attached content is not available.
/// </summary>
public sealed record MessageAttachmentDto(
    MessageAttachmentType Type, Guid ReferenceId, bool IsAvailable, string? Name, string? Description);

public sealed record MessageCursorDto(DateTime CreatedAt, Guid Id);

public sealed record MessagePageDto(List<ChatMessageDto> Items, MessageCursorDto? NextCursor, bool HasMore);

public sealed record ConversationUserDto(Guid UserId, string? Email, bool CanMessage);

public sealed record UserSearchPageDto(List<ConversationUserDto> Items, int TotalCount);
