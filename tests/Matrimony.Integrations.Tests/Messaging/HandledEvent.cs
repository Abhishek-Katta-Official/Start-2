namespace Matrimony.Integrations.Tests.Messaging;

public sealed record HandledEvent(string SubscriberName, Guid EventId, Guid ScopeMarker);
