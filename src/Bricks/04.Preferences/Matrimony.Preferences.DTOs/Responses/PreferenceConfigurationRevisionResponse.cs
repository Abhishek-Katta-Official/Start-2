namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceConfigurationRevisionResponse(int Revision, string Summary, Guid PublishedByUserId, DateTimeOffset PublishedOn);
