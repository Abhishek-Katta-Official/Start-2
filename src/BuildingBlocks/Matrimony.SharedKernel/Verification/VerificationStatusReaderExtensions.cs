namespace Matrimony.SharedKernel.Verification;

public static class VerificationStatusReaderExtensions
{
    public static async Task<IReadOnlyList<VerifiedAttribute>> ListCurrentForAsync(this IVerificationStatusReader reader, Guid memberUserId, CancellationToken cancellationToken) =>
        (await reader.ListCurrentAsync([memberUserId], cancellationToken)).GetValueOrDefault(memberUserId) ?? [];
}
