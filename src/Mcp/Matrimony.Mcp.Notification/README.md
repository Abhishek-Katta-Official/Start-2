# 18 - Notification (MCP)

**Group:** Trust & Platform
**Project:** `Matrimony.Mcp.Notification`
**Wraps module:** [`Matrimony.Modules.Notification`](../../Modules/Matrimony.Modules.Notification/README.md)
**Tool name prefix:** `notification_`

MCP (Model Context Protocol) tools for the Notification brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/NotificationTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `NotificationMcpExtensions.cs` | `AddNotificationTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `notification_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `notification_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Notification` (plus SharedKernel through it). Never reference another brick.
