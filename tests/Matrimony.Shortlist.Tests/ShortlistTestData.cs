using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Tests;

public static class ShortlistTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 5, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid OwnerUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid CandidateUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static MemberShortlist CreateShortlist() => MemberShortlist.Create(OwnerUserId, "Family Review", null, 1, OwnerUserId, Now);

    public static ShortlistEntry CreateEntry(MemberShortlist? shortlist = null) =>
        ShortlistEntry.Create(shortlist ?? CreateShortlist(), new ShortlistEntryDraft(CandidateUserId, null), OwnerUserId, 0, Now);

    public static ShortlistReminderDraft CreateReminderDraft(DateTimeOffset remindAt, string? timeZoneId = null) =>
        new(ShortlistReminderType.Review, "Discuss with family", null, remindAt, timeZoneId);
}
