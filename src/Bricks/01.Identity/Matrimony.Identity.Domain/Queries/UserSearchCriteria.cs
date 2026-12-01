using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Queries;

public sealed record UserSearchCriteria(string? Text, UserAccountStatus? Status, bool? IsStaff, int Page, int PageSize);
