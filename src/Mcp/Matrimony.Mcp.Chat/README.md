# 09 - Chat (MCP)

**Group:** Engagement
**Project:** `Matrimony.Mcp.Chat`
**Wraps module:** [`Matrimony.Modules.Chat`](../../Modules/Matrimony.Modules.Chat/README.md)
**Tool name prefix:** `chat_`

MCP (Model Context Protocol) tools for the Chat brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/ChatTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `ChatMcpExtensions.cs` | `AddChatTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `chat_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `chat_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Chat` (plus SharedKernel through it). Never reference another brick.
