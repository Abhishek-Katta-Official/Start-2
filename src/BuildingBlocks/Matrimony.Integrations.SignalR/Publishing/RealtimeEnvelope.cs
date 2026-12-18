using System.Text.Json;

namespace Matrimony.Integrations.SignalR.Publishing;

public sealed record RealtimeEnvelope(string Topic, JsonElement Payload, DateTimeOffset OccurredOn);
