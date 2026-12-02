namespace Matrimony.Member.Domain.Queries;

public sealed record MemberSearchResult(IReadOnlyList<MemberSearchRow> Rows, int TotalCount);
