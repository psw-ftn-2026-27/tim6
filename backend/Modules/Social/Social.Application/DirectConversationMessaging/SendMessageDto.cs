namespace Social.Application.DirectConversationMessaging;

public sealed record SendMessageDto(string Content, SendAttachmentDto? Attachment = null);
