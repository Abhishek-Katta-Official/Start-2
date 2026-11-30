# 20 - Reporting (MCP)

**Group:** Trust & Platform
**Project:** `Matrimony.Mcp.Reporting`
**Wraps module:** [`Matrimony.Modules.Reporting`](../../Modules/Matrimony.Modules.Reporting/README.md)
**Tool name prefix:** `reporting_`

MCP (Model Context Protocol) tools for the Reporting brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/ReportingTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `ReportingMcpExtensions.cs` | `AddReportingTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `reporting_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `reporting_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Reporting` (plus SharedKernel through it). Never reference another brick.
