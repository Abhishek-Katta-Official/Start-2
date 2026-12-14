namespace Matrimony.Integrations.Tests.Messaging;

public sealed record SamplePayload(Guid RecipientUserId, string TypeCode);
