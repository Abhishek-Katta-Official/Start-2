using Matrimony.SharedKernel;

namespace Matrimony.Branch.Infrastructure.Persistence.Seeds;

public static class BranchOpeningPeriodSeed
{
    private static readonly Guid[] Branches = [SeedIdentifiers.HyderabadBranch, SeedIdentifiers.KarimnagarBranch, SeedIdentifiers.BengaluruBranch];

    private static readonly DayOfWeek[] WorkingDays = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday];

    public static object[] Create() =>
        Branches.SelectMany((branchId, branchIndex) => WorkingDays.Select(day => CreatePeriod(branchId, (branchIndex * 10) + (int)day, day))).ToArray();

    private static object CreatePeriod(Guid branchId, int number, DayOfWeek day) =>
        new { Id = Guid.Parse($"0193a000-0000-7000-8000-0000000005{number:00}"), BranchId = branchId, Day = day, OpensAt = new TimeOnly(10, 0), ClosesAt = new TimeOnly(18, 30), CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false };
}
