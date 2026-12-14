namespace Matrimony.SharedKernel.Chat;

public static class ChatEventTypes
{
    public const string ConversationOpened = "ConversationOpened";
    public const string MessageSent = "MessageSent";
    public const string ConversationSuspended = "ConversationSuspended";
    public const string ConversationReactivated = "ConversationReactivated";
    public const string ConversationClosed = "ConversationClosed";
    public const string MessagesDelivered = "MessagesDelivered";
}
