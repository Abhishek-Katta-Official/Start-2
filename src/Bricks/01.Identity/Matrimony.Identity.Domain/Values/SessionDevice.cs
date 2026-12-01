using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Values;

public sealed record SessionDevice(string? Name, DeviceType Type, string? IpAddress, string? UserAgent);
