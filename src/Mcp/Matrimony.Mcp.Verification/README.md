# 16 - Verification (MCP)

**Group:** Trust & Platform
**Project:** `Matrimony.Mcp.Verification`
**Wraps module:** [`Matrimony.Modules.Verification`](../../Modules/Matrimony.Modules.Verification/README.md)
**Tool name prefix:** `verification_`

MCP (Model Context Protocol) tools for the Verification brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/VerificationTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `VerificationMcpExtensions.cs` | `AddVerificationTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `verification_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `verification_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Verification` (plus SharedKernel through it). Never reference another brick.
