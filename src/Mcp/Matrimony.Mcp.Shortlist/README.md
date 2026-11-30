# 08 - Shortlist (MCP)

**Group:** Engagement
**Project:** `Matrimony.Mcp.Shortlist`
**Wraps module:** [`Matrimony.Modules.Shortlist`](../../Modules/Matrimony.Modules.Shortlist/README.md)
**Tool name prefix:** `shortlist_`

MCP (Model Context Protocol) tools for the Shortlist brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/ShortlistTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `ShortlistMcpExtensions.cs` | `AddShortlistTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `shortlist_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `shortlist_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Shortlist` (plus SharedKernel through it). Never reference another brick.
