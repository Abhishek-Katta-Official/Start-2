namespace Matrimony.Member.DTOs.Responses;

public sealed record MergePreviewResponse(MemberAccountResponse Source, MemberAccountResponse Target, int LinkedUsers, int TenantAssociations, int Tags, int AccessGrants, int Consents, int Relationships, bool CanMerge, IReadOnlyList<string> Notes);
