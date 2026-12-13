using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class MemberCreatedPayload
{
    public const string ConsentPrefix = "consent.";

    public const string ConsentVersion = "consentVersion";

    public const string ConsentChannel = "consentChannel";

    public const string ConsentCapturedByUserId = "consentCapturedByUserId";

    public const string Granted = "Granted";

    public const string Denied = "Denied";

    public static (string Key, string? Value)[] Describe(string memberNumber, MemberType memberType, RegistrationConsents consents, Guid? capturedByUserId) =>
    [
        ("memberNumber", memberNumber),
        ("memberType", memberType.ToString()),
        .. DescribeConsents(consents, capturedByUserId),
    ];

    private static IEnumerable<(string Key, string? Value)> DescribeConsents(RegistrationConsents consents, Guid? capturedByUserId) =>
        consents.Decisions.Count == 0
            ? []
            : consents.Decisions
                .GroupBy(decision => decision.Type)
                .Select(group => (ConsentPrefix + group.Key, (string?)(group.Last().IsGranted ? Granted : Denied)))
                .Prepend((ConsentCapturedByUserId, capturedByUserId?.ToString()))
                .Prepend((ConsentChannel, consents.Channel.ToString()))
                .Prepend((ConsentVersion, consents.Version));
}
