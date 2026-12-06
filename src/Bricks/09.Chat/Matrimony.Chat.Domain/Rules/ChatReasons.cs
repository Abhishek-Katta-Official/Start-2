namespace Matrimony.Chat.Domain.Rules;

public static class ChatReasons
{
    public const string Opened = "opened_after_mutual_interest";
    public const string MemberBlocked = "member_blocked";
    public const string MemberUnblocked = "member_unblocked";
    public const string ConnectionClosed = "connection_closed";
    public const string ClosedByMember = "closed_by_member";
}
