using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Values;

namespace Matrimony.Chat.Tests;

public static class ChatTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    public static readonly Guid Alice = Guid.Parse("019b0000-0000-7000-8000-00000000a11c");

    public static readonly Guid Bob = Guid.Parse("019b0000-0000-7000-8000-000000000b0b");

    public static readonly Guid Parent = Guid.Parse("019b0000-0000-7000-8000-0000000000aa");

    public static Conversation Conversation() => Domain.Entities.Conversation.Open("CHT-000001", Bob, Alice, Bob, Now);

    public static ChatMessage Message(Guid sender, string text = "Hello", Guid? actor = null) =>
        ChatMessage.Send(Guid.NewGuid(), 1, new ChatMessageDraft(sender, actor ?? sender, "client-1", text), Now);
}
