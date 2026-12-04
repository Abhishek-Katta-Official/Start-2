namespace Matrimony.SharedKernel.Interests;

public sealed record ConnectionCapabilities(bool IsChatAvailable, bool IsContactSharingAvailable)
{
    public static readonly ConnectionCapabilities None = new(false, false);
}
