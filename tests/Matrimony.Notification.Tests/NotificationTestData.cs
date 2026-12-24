using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests;

public static class NotificationTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid RecipientUserId = Guid.Parse("019b0000-0000-7000-8000-00000000a001");

    public static NotificationRequest InterestReceived(Guid? sourceEventId = null, string? deepLink = "/interests", IReadOnlyDictionary<string, string>? variables = null) =>
        new(
            NotificationSourceModules.Interest,
            sourceEventId ?? Guid.Parse("019b0000-0000-7000-8000-00000000b001"),
            RecipientUserId,
            "interest.received",
            variables ?? new Dictionary<string, string> { ["interestId"] = "019b0000-0000-7000-8000-00000000c001" },
            deepLink,
            null,
            null,
            null,
            Now);

    public static NotificationRequest NewInterest(string? groupKey = "interest.received") =>
        InterestReceived(Guid.NewGuid()) with { GroupKey = groupKey };

    public static NotificationRequest NewChatMessage(string conversationId) =>
        new(NotificationSourceModules.Chat, Guid.NewGuid(), RecipientUserId, "chat.message_received", new Dictionary<string, string>(), $"/chat/{conversationId}", $"chat:{conversationId}", null, null, Now);

    public static NotificationRequest WithType(this NotificationRequest request, string typeCode) => request with { TypeCode = typeCode };
}
