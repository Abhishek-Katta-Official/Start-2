using System.ComponentModel;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Chat.Mcp.Tools;

[McpServerToolType]
public sealed class ChatTools(IConversationService conversations)
{
    [McpServerTool(Name = "chat_calculate_statistics", ReadOnly = true)]
    [Description("Counts conversations and messages. Message content is never returned by MCP tools.")]
    public Task<ChatStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        conversations.CalculateStatisticsAsync(cancellationToken);
}
