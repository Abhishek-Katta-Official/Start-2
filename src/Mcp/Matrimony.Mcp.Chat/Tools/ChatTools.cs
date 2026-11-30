using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Matrimony.Mcp.Chat.Tools;

/// <summary>
/// MCP tools for brick 09 - Chat (Engagement).
/// Tools call into the Chat module's Application layer; keep business logic out of this class.
/// </summary>
[McpServerToolType]
public sealed class ChatTools
{
    [McpServerTool(Name = "chat_status", ReadOnly = true)]
    [Description("Returns the status of the Chat module.")]
    public object Status() => new { module = "Chat", status = "ok" };
}
