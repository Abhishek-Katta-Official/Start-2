namespace Matrimony.Identity.DTOs.Requests;

public sealed record PasswordLoginRequest(string Identifier, string Password, DeviceRequest? Device);
