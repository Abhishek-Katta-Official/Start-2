using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Queries;

namespace Matrimony.Identity.Infrastructure.Repositories.Querying;

public static class UserSearchQueryExtensions
{
    public static IQueryable<UserAccount> ApplyCriteria(this IQueryable<UserAccount> users, UserSearchCriteria criteria) =>
        users
            .Where(user => criteria.Status == null || user.Status == criteria.Status)
            .Where(user => criteria.IsStaff == null || (user.Role != UserRole.Member) == criteria.IsStaff)
            .Where(user => criteria.Text == null
                || (user.DisplayName != null && user.DisplayName.Contains(criteria.Text))
                || (user.Email != null && user.Email.Contains(criteria.Text))
                || (user.PhoneNumber != null && user.PhoneNumber.Contains(criteria.Text))
                || user.PublicId.ToString() == criteria.Text);
}
