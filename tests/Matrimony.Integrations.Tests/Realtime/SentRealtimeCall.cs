namespace Matrimony.Integrations.Tests.Realtime;

public sealed record SentRealtimeCall(IReadOnlyList<string> Groups, string Method, object?[] Arguments);
