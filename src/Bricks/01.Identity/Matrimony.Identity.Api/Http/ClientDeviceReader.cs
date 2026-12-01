using Matrimony.Identity.DTOs.Requests;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Identity.Api.Http;

public static class ClientDeviceReader
{
    public static ClientDevice ReadDevice(this HttpContext http, DeviceRequest? device = null) =>
        new(device?.Name ?? http.Request.Headers.UserAgent.ToString().Split(' ').FirstOrDefault(),
            device?.Type ?? (http.IsNative() ? "Mobile" : "Web"),
            http.Connection.RemoteIpAddress?.ToString(),
            http.Request.Headers.UserAgent.ToString());
}
