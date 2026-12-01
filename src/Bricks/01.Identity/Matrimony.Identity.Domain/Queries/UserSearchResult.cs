using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Queries;

public sealed record UserSearchResult(IReadOnlyList<UserAccount> Users, int TotalCount);
