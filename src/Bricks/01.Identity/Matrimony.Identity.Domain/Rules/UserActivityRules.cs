using System.Linq.Expressions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Rules;

public static class UserActivityRules
{
    public const int ActiveMemberPageSize = 500;

    public static readonly TimeSpan RecordingInterval = TimeSpan.FromMinutes(15);

    public static bool ShouldRecord(DateTimeOffset? lastActiveOn, DateTimeOffset now) =>
        lastActiveOn is not { } last || now - last >= RecordingInterval;

    public static Expression<Func<UserAccount, bool>> HasMemberActivity() =>
        user => user.Role == UserRole.Member && user.LastActiveOn != null;

    public static Expression<Func<UserAccount, bool>> IsMemberActiveSince(DateTimeOffset since) =>
        user => user.Role == UserRole.Member && user.LastActiveOn != null && user.LastActiveOn >= since;
}
