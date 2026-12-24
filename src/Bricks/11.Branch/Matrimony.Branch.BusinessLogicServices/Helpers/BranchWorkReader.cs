using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchWorkReader(IEnumerable<IBranchWorkCounter> counters)
{
    private static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
    {
        [BranchWorkCodes.Members] = "members",
        [BranchWorkCodes.Matchmakers] = "matchmakers",
        [BranchWorkCodes.Staff] = "staff with access",
        [BranchWorkCodes.Moves] = "open moves",
    };

    public async Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken)
    {
        var counts = new List<BranchWorkCount>();
        foreach (var counter in counters) counts.AddRange(await counter.CountAsync(branchIds, cancellationToken));
        return counts;
    }

    public async Task EnsureNoneAsync(Guid branchId, CancellationToken cancellationToken)
    {
        var open = (await CountAsync([branchId], cancellationToken)).Where(count => count.Count > 0).Select(count => $"{count.Count} {Labels.GetValueOrDefault(count.Code, count.Code)}").ToList();
        if (open.Count > 0) throw BranchErrors.Invalid("work_open", $"Move everyone to another branch first. Still here: {string.Join(", ", open)}.");
    }
}
