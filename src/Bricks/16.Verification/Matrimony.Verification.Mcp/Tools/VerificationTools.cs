using System.ComponentModel;
using Matrimony.SharedKernel.Verification;
using ModelContextProtocol.Server;

namespace Matrimony.Verification.Mcp.Tools;

[McpServerToolType]
public sealed class VerificationTools(IVerificationStatusReader service)
{
    [McpServerTool(Name = "verification_list_current", ReadOnly = true)]
    [Description("Lists the checks that currently apply to a member: what was compared, how, when and until when. Never returns documents.")]
    public Task<IReadOnlyList<VerifiedAttribute>> ListCurrentAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        service.ListCurrentForAsync(memberUserId, cancellationToken);
}
