using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Chat.Tools;

namespace Matrimony.Mcp.Chat;

public static class ChatMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Chat brick.</summary>
    public static IMcpServerBuilder AddChatTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ChatTools>();
}
