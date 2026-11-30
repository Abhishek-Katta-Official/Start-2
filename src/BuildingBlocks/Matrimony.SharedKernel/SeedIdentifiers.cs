namespace Matrimony.SharedKernel;

public static class SeedIdentifiers
{
    public static readonly DateTimeOffset SeededOn = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    public static readonly Guid PlatformAdminUser = Guid.Parse("0193a000-0000-7000-8000-000000000100");

    public static readonly Guid LakshmiUser = Guid.Parse("0193a000-0000-7000-8000-000000000101");

    public static readonly Guid KiranUser = Guid.Parse("0193a000-0000-7000-8000-000000000102");

    public static readonly Guid AnithaUser = Guid.Parse("0193a000-0000-7000-8000-000000000103");

    public static readonly Guid SriLakshmiTenant = Guid.Parse("0193a000-0000-7000-8000-000000000200");

    public static readonly Guid HyderabadBranch = Guid.Parse("0193a000-0000-7000-8000-000000000301");

    public static readonly Guid KarimnagarBranch = Guid.Parse("0193a000-0000-7000-8000-000000000302");

    public static readonly Guid BengaluruBranch = Guid.Parse("0193a000-0000-7000-8000-000000000303");

    public static readonly Guid LakshmiMatchmaker = Guid.Parse("0193a000-0000-7000-8000-000000000401");

    public static readonly Guid KiranMatchmaker = Guid.Parse("0193a000-0000-7000-8000-000000000402");

    public static readonly Guid AnithaMatchmaker = Guid.Parse("0193a000-0000-7000-8000-000000000403");
}
