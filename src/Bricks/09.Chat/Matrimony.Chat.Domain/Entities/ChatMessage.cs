using Matrimony.Chat.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ChatMessage : Entity
{
    private ChatMessage()
    {
    }

    public ChatMessageStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static ChatMessage Create() => new()
    {
        Status = ChatMessageStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = ChatMessageStatus.Active;

    public void Archive() => Status = ChatMessageStatus.Archived;
}
