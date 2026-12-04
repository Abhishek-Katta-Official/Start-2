namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistSettingsRequest(int FreeLimit, int PaidLimit, int? MaxShortlists = null);
