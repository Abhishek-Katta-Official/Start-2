namespace Matrimony.Identity.DTOs.Requests;

public sealed record ChangePasswordRequest(string? CurrentPassword, string NewPassword);
