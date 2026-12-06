namespace Matrimony.Tenant.DTOs.Requests;

public sealed record TenantLifecycleRequest(string? Reason, string? ExpectedVersion, bool ConfirmExportAndRetention = false);
