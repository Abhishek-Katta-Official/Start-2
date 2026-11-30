using System.ComponentModel;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Chat.Mcp.Tools;

[McpServerToolType]
public sealed class ChatTools(IChatMessageService service)
{
    [McpServerTool(Name = "chat_list", ReadOnly = true)]
    [Description("Lists every chat message record in the Chat brick.")]
    public Task<IReadOnlyList<ChatMessageResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "chat_find", ReadOnly = true)]
    [Description("Finds one chat message record by its id.")]
    public Task<ChatMessageResponse?> FindAsync(
        [Description("The chat message id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "chat_create", Destructive = false)]
    [Description("Creates a new chat message record in the Pending status.")]
    public Task<ChatMessageResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "chat_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived chat message counts.")]
    public Task<ChatMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
