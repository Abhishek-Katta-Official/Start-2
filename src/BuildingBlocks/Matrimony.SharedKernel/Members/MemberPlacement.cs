namespace Matrimony.SharedKernel.Members;

public sealed record MemberPlacement(Guid? TenantId, Guid? BranchId)
{
    public static readonly MemberPlacement None = new(null, null);
}
