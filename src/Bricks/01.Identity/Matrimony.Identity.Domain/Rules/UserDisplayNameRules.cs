using System.Linq.Expressions;
using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Rules;

public static class UserDisplayNameRules
{
    public static Expression<Func<UserAccount, bool>> HasDisplayName() =>
        user => user.DisplayName != null && user.DisplayName != "";
}
