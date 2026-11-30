# 11 - Branch (MCP)

**Group:** Bureau Network
**Project:** `Matrimony.Mcp.Branch`
**Wraps module:** [`Matrimony.Modules.Branch`](../../Modules/Matrimony.Modules.Branch/README.md)
**Tool name prefix:** `branch_`

MCP (Model Context Protocol) tools for the Branch brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/BranchTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `BranchMcpExtensions.cs` | `AddBranchTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `branch_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `branch_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Branch` (plus SharedKernel through it). Never reference another brick.
