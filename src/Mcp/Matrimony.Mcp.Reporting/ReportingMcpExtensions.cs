using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Reporting.Tools;

namespace Matrimony.Mcp.Reporting;

public static class ReportingMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Reporting brick.</summary>
    public static IMcpServerBuilder AddReportingTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ReportingTools>();
}
