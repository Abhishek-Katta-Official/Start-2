namespace Matrimony.SharedKernel.Safety;

public static class PrivacyActions
{
    public const string ViewProfile = "profile.view";

    public const string Discover = "search.discover";

    public const string SendInterest = "interest.send";

    public const string SendMessage = "chat.send";

    public static readonly IReadOnlyList<string> All = [ViewProfile, Discover, SendInterest, SendMessage];
}
