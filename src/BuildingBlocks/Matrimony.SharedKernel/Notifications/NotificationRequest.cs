namespace Matrimony.SharedKernel.Notifications;

public sealed record NotificationRequest(string SourceModule, Guid SourceEventId, Guid RecipientUserId, string TypeCode, IReadOnlyDictionary<string, string> Variables, string? DeepLink, string? GroupKey, Guid? TenantId, Guid? ActorUserId, DateTimeOffset OccurredOn);
