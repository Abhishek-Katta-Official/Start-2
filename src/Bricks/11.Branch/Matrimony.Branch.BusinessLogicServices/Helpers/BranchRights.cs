using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed record BranchRights(IReadOnlyList<BranchAction> Actions, bool CanEdit);
