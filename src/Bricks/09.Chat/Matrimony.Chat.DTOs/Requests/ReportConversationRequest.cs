namespace Matrimony.Chat.DTOs.Requests;

public sealed record ReportConversationRequest(Guid? MessageId, string ReportType, string? Description);
