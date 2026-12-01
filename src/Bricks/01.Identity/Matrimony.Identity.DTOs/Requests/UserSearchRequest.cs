namespace Matrimony.Identity.DTOs.Requests;

public sealed record UserSearchRequest(string? Text, string? Status, bool? IsStaff, int? Page, int? PageSize);
