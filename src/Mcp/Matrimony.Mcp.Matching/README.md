# 06 - Matching (MCP)

**Group:** Discovery & Matching
**Project:** `Matrimony.Mcp.Matching`
**Wraps module:** [`Matrimony.Modules.Matching`](../../Modules/Matrimony.Modules.Matching/README.md)
**Tool name prefix:** `matching_`

MCP (Model Context Protocol) tools for the Matching brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/MatchingTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `MatchingMcpExtensions.cs` | `AddMatchingTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `matching_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `matching_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Matching` (plus SharedKernel through it). Never reference another brick.
