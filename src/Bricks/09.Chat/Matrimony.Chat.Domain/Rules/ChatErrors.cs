using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Rules;

public static class ChatErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"chat.{reason}", message);

    public static BusinessRuleException NotFound() => new("chat.not_found", "This conversation or message does not exist or you can't see it.");

    public static BusinessRuleException Forbidden() => new("chat.forbidden", "You can't act for this member in chat.");

    public static BusinessRuleException NotAvailable() => new("chat.not_available", "Chat is not available with this member.");

    public static BusinessRuleException Restricted() => new("chat.restricted", "Chat is not available for your account right now.");

    public static BusinessRuleException UpgradeRequired() => new("chat.upgrade_required", "Chat needs a plan with chat for you or the other member.");

    public static BusinessRuleException ConversationNotActive(string status) => new("chat.conversation_not_active", $"This conversation is {status.ToLowerInvariant()}; new messages can't be sent.");

    public static BusinessRuleException InvalidTransition(string from, string to) => new("chat.invalid_transition", $"A conversation that is {from} can't become {to}.");

    public static BusinessRuleException Conflict(string message) => new("chat.conflict", message);
}
