using System.ComponentModel;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Verification.Mcp.Tools;

[McpServerToolType]
public sealed class VerificationTools(IVerificationRequestService service)
{
    [McpServerTool(Name = "verification_list", ReadOnly = true)]
    [Description("Lists every verification request record in the Verification brick.")]
    public Task<IReadOnlyList<VerificationRequestResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "verification_find", ReadOnly = true)]
    [Description("Finds one verification request record by its id.")]
    public Task<VerificationRequestResponse?> FindAsync(
        [Description("The verification request id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "verification_create", Destructive = false)]
    [Description("Creates a new verification request record in the Pending status.")]
    public Task<VerificationRequestResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "verification_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived verification request counts.")]
    public Task<VerificationRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
