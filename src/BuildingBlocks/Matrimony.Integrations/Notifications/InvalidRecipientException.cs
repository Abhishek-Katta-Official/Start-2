namespace Matrimony.Integrations.Notifications;

public sealed class InvalidRecipientException(string message) : Exception(message);
