namespace Matrimony.Integrations.Abstractions.Realtime;

public sealed record RealtimeMessage(string Topic, string PayloadJson, DateTimeOffset OccurredOn);
