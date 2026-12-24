using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class DelegationRules
{
    public static readonly IReadOnlyList<int> DayOptions = [30, 90, 180];

    public static int RequireDays(int days) =>
        DayOptions.Contains(days) ? days : throw MatchmakerErrors.Invalid("days_unknown", "Choose 30, 90 or 180 days.");

    public static DelegationMethod RequireStaffMethod(string? method) => method switch
    {
        nameof(DelegationMethod.InPerson) => DelegationMethod.InPerson,
        nameof(DelegationMethod.Phone) => DelegationMethod.Phone,
        _ => throw MatchmakerErrors.Invalid("method_unknown", "Choose in person or by phone.")
    };

    public static bool CanStaffRecord(MatchmakerDelegation? latest) => latest is not { IsWithdrawnByMember: true };

    public static void EnsureStaffCanRecord(MatchmakerDelegation? latest)
    {
        if (!CanStaffRecord(latest)) throw MatchmakerErrors.PermissionWithdrawn();
    }
}
