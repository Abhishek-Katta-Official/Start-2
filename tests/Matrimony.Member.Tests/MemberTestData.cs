using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Tests;

public static class MemberTestData
{
    public static readonly Guid MemberKeyUser = Guid.Parse("00000000-0000-0000-0000-00000000000a");

    public static readonly Guid Parent = Guid.Parse("00000000-0000-0000-0000-00000000000b");

    public static readonly Guid Staff = Guid.Parse("00000000-0000-0000-0000-00000000000c");

    public static readonly DateTimeOffset Now = new(2026, 12, 2, 9, 0, 0, TimeSpan.Zero);

    public static ChangeContext Context(Guid? actor = null) => new(actor ?? Staff, Now, Guid.NewGuid());

    public static MemberAccount ActiveMember() =>
        MemberAccount.Register(MemberKeyUser, MemberType.Individual, ProfileFor.Myself, "MBR-000001", MemberAccountStatus.Active, RegistrationConsents.None, Context(MemberKeyUser));

    public static MemberAccount MemberIn(MemberAccountStatus status) =>
        MemberAccount.Register(MemberKeyUser, MemberType.Individual, ProfileFor.Myself, "MBR-000002", status, RegistrationConsents.None, Context(MemberKeyUser));

    public static StatusReason Reason(string code = "TEST") => new(code, null);
}
