using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class RegistrationPolicy
{
    public static readonly IReadOnlyList<ConsentType> RequiredConsents = [ConsentType.Terms, ConsentType.Privacy];

    public const string CurrentPolicyVersion = "2026-12";

    public static MemberAccountStatus InitialStatus(RegistrationChannel channel) =>
        channel is RegistrationChannel.Import or RegistrationChannel.Api ? MemberAccountStatus.Pending : MemberAccountStatus.Active;

    public static MemberType MemberTypeFor(RegistrationKind kind) => kind switch
    {
        RegistrationKind.FamilyManaged => MemberType.FamilyManaged,
        RegistrationKind.BureauAssisted => MemberType.BureauCreated,
        _ => MemberType.Individual
    };

    public static ConsentChannel ConsentChannelFor(RegistrationChannel channel) => channel switch
    {
        RegistrationChannel.Mobile => ConsentChannel.Mobile,
        RegistrationChannel.Branch => ConsentChannel.Branch,
        RegistrationChannel.Admin or RegistrationChannel.Import or RegistrationChannel.Api => ConsentChannel.Admin,
        _ => ConsentChannel.Web
    };

    public static RegistrationConsents ConsentsFor(RegistrationPlan plan) =>
        new(plan.Consents, CurrentPolicyVersion, ConsentChannelFor(plan.Channel));

    public static string DefaultSourceCode(RegistrationKind kind, RegistrationChannel channel) =>
        kind == RegistrationKind.BureauAssisted ? "WALK_IN" : channel == RegistrationChannel.Mobile ? "MOBILE_APP" : "WEBSITE";
}
