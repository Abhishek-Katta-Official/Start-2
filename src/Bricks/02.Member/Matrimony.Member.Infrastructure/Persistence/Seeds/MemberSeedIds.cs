using Matrimony.SharedKernel;

namespace Matrimony.Member.Infrastructure.Persistence.Seeds;

public static class MemberSeedIds
{
    public static readonly Guid GlobalSequence = Guid.Parse("0193a000-0000-7000-8000-000000002000");

    public static readonly Guid HyderabadSequence = Guid.Parse("0193a000-0000-7000-8000-000000002001");

    public static readonly Guid KarimnagarSequence = Guid.Parse("0193a000-0000-7000-8000-000000002002");

    public static readonly Guid BengaluruSequence = Guid.Parse("0193a000-0000-7000-8000-000000002003");

    public static Guid Source(int index) => Guid.Parse($"0193a000-0000-7000-8000-0000000021{index:D2}");

    public static Guid Tag(int index) => Guid.Parse($"0193a000-0000-7000-8000-0000000022{index:D2}");

    public static readonly DateTimeOffset SeededOn = SeedIdentifiers.SeededOn;
}
