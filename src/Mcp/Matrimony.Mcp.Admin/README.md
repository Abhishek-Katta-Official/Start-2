# 19 - Admin (MCP)

**Group:** Trust & Platform
**Project:** `Matrimony.Mcp.Admin`
**Wraps module:** [`Matrimony.Modules.Admin`](../../Modules/Matrimony.Modules.Admin/README.md)
**Tool name prefix:** `admin_`

MCP (Model Context Protocol) tools for the Admin brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/AdminTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `AdminMcpExtensions.cs` | `AddAdminTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `admin_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `admin_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Admin` (plus SharedKernel through it). Never reference another brick.
