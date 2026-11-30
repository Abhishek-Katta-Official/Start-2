# 01 - Identity (MCP)

**Group:** Identity & Member
**Project:** `Matrimony.Mcp.Identity`
**Wraps module:** [`Matrimony.Modules.Identity`](../../Modules/Matrimony.Modules.Identity/README.md)
**Tool name prefix:** `identity_`

MCP (Model Context Protocol) tools for the Identity brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/IdentityTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `IdentityMcpExtensions.cs` | `AddIdentityTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `identity_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `identity_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Identity` (plus SharedKernel through it). Never reference another brick.
