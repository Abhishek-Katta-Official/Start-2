namespace Matrimony.Chat.DTOs.Requests;

public sealed record ConversationPreferenceRequest(bool IsMuted, bool IsArchived, bool IsPinned);
