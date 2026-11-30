# 03 - Profile (MCP)

**Group:** Identity & Member
**Project:** `Matrimony.Mcp.Profile`
**Wraps module:** [`Matrimony.Modules.Profile`](../../Modules/Matrimony.Modules.Profile/README.md)
**Tool name prefix:** `profile_`

MCP (Model Context Protocol) tools for the Profile brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/ProfileTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `ProfileMcpExtensions.cs` | `AddProfileTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `profile_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `profile_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Profile` (plus SharedKernel through it). Never reference another brick.
