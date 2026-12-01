namespace Matrimony.Identity.DTOs.Requests;

public sealed record ClientDevice(string? Name, string? Type, string? IpAddress, string? UserAgent);
