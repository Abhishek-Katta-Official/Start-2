# 05 - Search (MCP)

**Group:** Discovery & Matching
**Project:** `Matrimony.Mcp.Search`
**Wraps module:** [`Matrimony.Modules.Search`](../../Modules/Matrimony.Modules.Search/README.md)
**Tool name prefix:** `search_`

MCP (Model Context Protocol) tools for the Search brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/SearchTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `SearchMcpExtensions.cs` | `AddSearchTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `search_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `search_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Search` (plus SharedKernel through it). Never reference another brick.
