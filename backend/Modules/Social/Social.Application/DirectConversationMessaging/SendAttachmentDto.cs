using Shared.Domain.Conversations;

namespace Social.Application.DirectConversationMessaging;

public sealed record SendAttachmentDto(MessageAttachmentType Type, Guid ReferenceId);
