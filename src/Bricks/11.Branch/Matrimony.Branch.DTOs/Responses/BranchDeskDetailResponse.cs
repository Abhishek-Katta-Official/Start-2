namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchDeskDetailResponse(
    BranchRecordResponse Branch,
    BranchOpeningResponse Opening,
    IReadOnlyList<BranchWorkResponse> Work,
    IReadOnlyList<BranchStaffResponse> Staff,
    IReadOnlyList<BranchHistoryResponse> History,
    IReadOnlyList<string> AllowedActions,
    bool CanEdit);
