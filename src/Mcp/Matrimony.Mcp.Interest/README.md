# 07 - Interest (MCP)

**Group:** Engagement
**Project:** `Matrimony.Mcp.Interest`
**Wraps module:** [`Matrimony.Modules.Interest`](../../Modules/Matrimony.Modules.Interest/README.md)
**Tool name prefix:** `interest_`

MCP (Model Context Protocol) tools for the Interest brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/InterestTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `InterestMcpExtensions.cs` | `AddInterestTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `interest_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `interest_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Interest` (plus SharedKernel through it). Never reference another brick.
