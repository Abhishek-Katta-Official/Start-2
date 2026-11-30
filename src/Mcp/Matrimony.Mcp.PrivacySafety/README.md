# 17 - PrivacySafety (MCP)

**Group:** Trust & Platform
**Project:** `Matrimony.Mcp.PrivacySafety`
**Wraps module:** [`Matrimony.Modules.PrivacySafety`](../../Modules/Matrimony.Modules.PrivacySafety/README.md)
**Tool name prefix:** `privacy_safety_`

MCP (Model Context Protocol) tools for the PrivacySafety brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/PrivacySafetyTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `PrivacySafetyMcpExtensions.cs` | `AddPrivacySafetyTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `privacy_safety_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `privacy_safety_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.PrivacySafety` (plus SharedKernel through it). Never reference another brick.
