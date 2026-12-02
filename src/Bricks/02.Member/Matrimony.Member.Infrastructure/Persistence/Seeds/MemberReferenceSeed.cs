using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Infrastructure.Persistence.Seeds;

public static class MemberReferenceSeed
{
    public const string WalkInSourceCode = "WALK_IN";

    private static readonly (string Code, string Name)[] SourceValues =
    [
        ("WEBSITE", "Website"), ("MOBILE_APP", "Mobile app"), (WalkInSourceCode, "Walk-in"), ("REFERRAL", "Referral"), ("SOCIAL_MEDIA", "Social media"),
        ("ADVERTISEMENT", "Advertisement"), ("PHONE_ENQUIRY", "Phone enquiry"), ("IMPORTED", "Imported"), ("PARTNER_BUREAU", "Partner bureau"),
    ];

    private static readonly (string Code, string Name, MemberTagCategory Category)[] TagValues =
    [
        ("VIP_CUSTOMER", "VIP customer", MemberTagCategory.Business), ("CONCIERGE_SERVICE", "Concierge service", MemberTagCategory.Service),
        ("WALK_IN_CUSTOMER", "Walk-in customer", MemberTagCategory.Acquisition), ("REFERRAL_CUSTOMER", "Referral customer", MemberTagCategory.Acquisition),
        ("HIGH_PRIORITY_SERVICE", "High-priority service", MemberTagCategory.Service),
    ];

    public static IEnumerable<object> Sources() => SourceValues.Select((source, index) => new
    {
        Id = MemberSeedIds.Source(index + 1), source.Code, source.Name, IsSystemDefined = true, IsActive = true, DisplayOrder = index + 1,
        CreatedOn = MemberSeedIds.SeededOn, CreatedBy = "seed", IsDeleted = false
    });

    public static IEnumerable<object> Tags() => TagValues.Select((tag, index) => new
    {
        Id = MemberSeedIds.Tag(index + 1), tag.Code, tag.Name, tag.Category, IsSystemDefined = true, IsActive = true,
        CreatedOn = MemberSeedIds.SeededOn, CreatedBy = "seed", IsDeleted = false
    });

    public static IEnumerable<object> Sequences() =>
    [
        Sequence(MemberSeedIds.GlobalSequence, null, null, "MBR"),
        Sequence(MemberSeedIds.HyderabadSequence, SeedIdentifiers.SriLakshmiTenant, SeedIdentifiers.HyderabadBranch, "HYD-MBR"),
        Sequence(MemberSeedIds.KarimnagarSequence, SeedIdentifiers.SriLakshmiTenant, SeedIdentifiers.KarimnagarBranch, "KRM-MBR"),
        Sequence(MemberSeedIds.BengaluruSequence, SeedIdentifiers.SriLakshmiTenant, SeedIdentifiers.BengaluruBranch, "BLR-MBR"),
    ];

    private static object Sequence(Guid id, Guid? tenantId, Guid? branchId, string prefix) => new
    {
        Id = id, TenantId = tenantId, BranchId = branchId, Prefix = prefix, CurrentValue = 0L, NumberLength = 6, ResetPeriod = SequenceResetPeriod.Never,
        IsActive = true, CreatedOn = MemberSeedIds.SeededOn, CreatedBy = "seed", IsDeleted = false
    };
}
