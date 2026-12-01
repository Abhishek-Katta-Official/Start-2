namespace Matrimony.SharedKernel;

public static class MatrimonyRoles
{
    public const string Member = "Member";

    public const string Matchmaker = "Matchmaker";

    public const string BranchAdmin = "BranchAdmin";

    public const string PlatformAdmin = "PlatformAdmin";

    public static readonly IReadOnlyList<string> Staff = [Matchmaker, BranchAdmin, PlatformAdmin];

    public static readonly IReadOnlyList<string> Supervisors = [BranchAdmin, PlatformAdmin];
}
