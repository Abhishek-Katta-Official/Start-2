using System.Text;
using System.Text.Json;
using Matrimony.Integrations.Abstractions.Realtime;

namespace Matrimony.Integrations.SignalR.Publishing;

public static class RealtimeEnvelopeMapper
{
    public const int MaximumPayloadBytes = 4 * 1024;

    public static RealtimeEnvelope MapToEnvelope(this RealtimeMessage message) =>
        Encoding.UTF8.GetByteCount(message.PayloadJson) <= MaximumPayloadBytes
            ? new RealtimeEnvelope(message.Topic, ParsePayload(message.PayloadJson), message.OccurredOn)
            : throw new ArgumentException($"Realtime message {message.Topic} has a payload over {MaximumPayloadBytes} bytes; send a hint and let the client fetch the content.", nameof(message));

    private static JsonElement ParsePayload(string payloadJson)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson);
        return document.RootElement.Clone();
    }
}
