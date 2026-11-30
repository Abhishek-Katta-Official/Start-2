# 12 - Matchmaker (MCP)

**Group:** Bureau Network
**Project:** `Matrimony.Mcp.Matchmaker`
**Wraps module:** [`Matrimony.Modules.Matchmaker`](../../Modules/Matrimony.Modules.Matchmaker/README.md)
**Tool name prefix:** `matchmaker_`

MCP (Model Context Protocol) tools for the Matchmaker brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/MatchmakerTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `MatchmakerMcpExtensions.cs` | `AddMatchmakerTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `matchmaker_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `matchmaker_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Matchmaker` (plus SharedKernel through it). Never reference another brick.
