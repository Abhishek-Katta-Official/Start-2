namespace Matrimony.Chat.Domain.Values;

public sealed record ChatMessageDraft(Guid SenderMemberUserId, Guid SenderUserId, string ClientMessageId, string Text);
