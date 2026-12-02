namespace Matrimony.Member.DTOs.Requests;

public sealed record TransferTenantRequest(Guid DestinationTenantId, Guid? DestinationBranchId, string Reason);
