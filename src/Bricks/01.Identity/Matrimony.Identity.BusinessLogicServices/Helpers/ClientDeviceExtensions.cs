using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Requests;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class ClientDeviceExtensions
{
    public static SessionDevice ToSessionDevice(this ClientDevice device) =>
        new(Trim(device.Name, 150), Enum.TryParse<DeviceType>(device.Type, true, out var type) ? type : DeviceType.Web, Trim(device.IpAddress, 64), Trim(device.UserAgent, 500));

    private static string? Trim(string? value, int length) => string.IsNullOrWhiteSpace(value) ? null : value.Trim()[..Math.Min(length, value.Trim().Length)];
}
