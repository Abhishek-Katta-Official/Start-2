using Matrimony.Chat.Domain.Enums;

namespace Matrimony.Chat.Domain.Values;

public sealed record ConversationStatusChange(ConversationStatus? From, ConversationStatus To, string Reason);
