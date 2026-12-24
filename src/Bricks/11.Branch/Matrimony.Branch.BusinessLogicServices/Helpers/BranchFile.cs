using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed record BranchFile(BureauBranch Branch, BranchOpeningResponse Opening, IReadOnlyList<BranchWorkCount> Work, IReadOnlyList<BranchStaffMember> Staff, IReadOnlyList<BranchHistoryEntry> History, IReadOnlyDictionary<Guid, string> Names);
