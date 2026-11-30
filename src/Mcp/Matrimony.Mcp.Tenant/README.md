# 10 - Tenant (MCP)

**Group:** Bureau Network
**Project:** `Matrimony.Mcp.Tenant`
**Wraps module:** [`Matrimony.Modules.Tenant`](../../Modules/Matrimony.Modules.Tenant/README.md)
**Tool name prefix:** `tenant_`

MCP (Model Context Protocol) tools for the Tenant brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/TenantTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `TenantMcpExtensions.cs` | `AddTenantTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `tenant_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `tenant_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Tenant` (plus SharedKernel through it). Never reference another brick.
