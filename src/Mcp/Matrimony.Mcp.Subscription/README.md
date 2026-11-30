# 14 - Subscription (MCP)

**Group:** Commerce
**Project:** `Matrimony.Mcp.Subscription`
**Wraps module:** [`Matrimony.Modules.Subscription`](../../Modules/Matrimony.Modules.Subscription/README.md)
**Tool name prefix:** `subscription_`

MCP (Model Context Protocol) tools for the Subscription brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/SubscriptionTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `SubscriptionMcpExtensions.cs` | `AddSubscriptionTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `subscription_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `subscription_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Subscription` (plus SharedKernel through it). Never reference another brick.
