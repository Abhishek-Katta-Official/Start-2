# 15 - Payment (MCP)

**Group:** Commerce
**Project:** `Matrimony.Mcp.Payment`
**Wraps module:** [`Matrimony.Modules.Payment`](../../Modules/Matrimony.Modules.Payment/README.md)
**Tool name prefix:** `payment_`

MCP (Model Context Protocol) tools for the Payment brick, so AI agents can use this module the same way the REST API does.

## Structure

| Path | Contents |
|------|----------|
| `Tools/PaymentTools.cs` | `[McpServerToolType]` class. Each `[McpServerTool]` method is one tool. |
| `PaymentMcpExtensions.cs` | `AddPaymentTools()`: registers this brick's tools with the MCP host. |

## Tools

| Tool | Read-only | Description |
|------|-----------|-------------|
| `payment_status` | Yes | Returns the module status. |

## Rules

- Prefix every tool name with `payment_` so names stay unique across bricks.
- Tools are thin: call the module's Application layer, never put business logic or data access here.
- Mark tools that don't change data with `ReadOnly = true`.
- Reference only `Matrimony.Modules.Payment` (plus SharedKernel through it). Never reference another brick.
