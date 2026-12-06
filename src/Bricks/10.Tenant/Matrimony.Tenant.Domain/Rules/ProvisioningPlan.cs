using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Rules;

public static class ProvisioningPlan
{
    public const int MaximumKeyLength = 100;

    public static readonly IReadOnlyList<ProvisioningStep> Steps = Enum.GetValues<ProvisioningStep>();

    public static ProvisioningStep Next(ProvisioningStep step) => step == ProvisioningStep.Finished ? step : step + 1;

    public static IReadOnlyList<ProvisioningStep> Completed(ProvisioningStep current) => Steps.Where(step => step < current).ToList();

    public static IReadOnlyList<ProvisioningStep> Remaining(ProvisioningStep current) => Steps.Where(step => step >= current && step != ProvisioningStep.Finished).ToList();

    public static string ResolveIdempotencyKey(string? idempotencyKey) =>
        string.IsNullOrWhiteSpace(idempotencyKey) ? Guid.CreateVersion7().ToString("N")
        : idempotencyKey.Trim().Length <= MaximumKeyLength ? idempotencyKey.Trim()
        : throw new BusinessRuleException("tenant.idempotency_key_invalid", $"The idempotency key can be at most {MaximumKeyLength} characters.");

    public static string ResolveBranchName(string? branchName, string city) =>
        branchName?.Trim() is { Length: > 0 and <= 150 } name ? name : $"{city} main branch";
}
