# 13 - Crm (MCP)

**Group:** Bureau Network
**Project:** `Matrimony.Mcp.Crm`
**Wraps module:** [`Matrimony.Modules.Crm`](../../Modules/Matrimony.Modules.Crm/README.md)
**Tool name prefix:** `crm_`

MCP (Model Context Protocol) tools for the Crm brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/CrmTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `CrmMcpExtensions.cs` | `AddCrmTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `crm_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `crm_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Crm` (plus SharedKernel through it). Never reference another brick.
