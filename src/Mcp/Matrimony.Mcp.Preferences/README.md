# 04 - Preferences (MCP)

**Group:** Identity & Member
**Project:** `Matrimony.Mcp.Preferences`
**Wraps module:** [`Matrimony.Modules.Preferences`](../../Modules/Matrimony.Modules.Preferences/README.md)
**Tool name prefix:** `preferences_`

MCP (Model Context Protocol) tools for the Preferences brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/PreferencesTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `PreferencesMcpExtensions.cs` | `AddPreferencesTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `preferences_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `preferences_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Preferences` (plus SharedKernel through it). Never reference another brick.
