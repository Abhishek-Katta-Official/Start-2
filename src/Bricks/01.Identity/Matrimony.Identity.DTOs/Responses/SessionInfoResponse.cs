namespace Matrimony.Identity.DTOs.Responses;

public sealed record SessionInfoResponse(Guid Id, string? DeviceName, string DeviceType, string? IpAddress, string? UserAgent, DateTimeOffset StartedOn, DateTimeOffset LastActivityOn, DateTimeOffset ExpiresOn, DateTimeOffset? RevokedOn, string Status, bool IsCurrent);
