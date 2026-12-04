namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistSettingsResponse(int FreeLimit, int PaidLimit, DateTimeOffset? UpdatedOn, int MaxShortlists);
