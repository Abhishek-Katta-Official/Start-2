# 02 - Member (MCP)

**Group:** Identity & Member
**Project:** `Matrimony.Mcp.Member`
**Wraps module:** [`Matrimony.Modules.Member`](../../Modules/Matrimony.Modules.Member/README.md)
**Tool name prefix:** `member_`

MCP (Model Context Protocol) tools for the Member brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/MemberTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `MemberMcpExtensions.cs` | `AddMemberTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `member_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `member_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Member` (plus SharedKernel through it). Never reference another brick.
