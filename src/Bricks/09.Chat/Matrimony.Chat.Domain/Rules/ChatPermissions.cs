namespace Matrimony.Chat.Domain.Rules;

public static class ChatPermissions
{
    public const string ConversationView = "CHAT.CONVERSATION.VIEW";
    public const string ConversationCreate = "CHAT.CONVERSATION.CREATE";
    public const string MessageSend = "CHAT.MESSAGE.SEND";
    public const string MessageEdit = "CHAT.MESSAGE.EDIT";
    public const string MessageDelete = "CHAT.MESSAGE.DELETE";
    public const string MessageRead = "CHAT.MESSAGE.READ";
    public const string AttachmentUpload = "CHAT.ATTACHMENT.UPLOAD";
    public const string AttachmentDownload = "CHAT.ATTACHMENT.DOWNLOAD";
    public const string ConversationMute = "CHAT.CONVERSATION.MUTE";
    public const string ConversationArchive = "CHAT.CONVERSATION.ARCHIVE";
    public const string ReportCreate = "CHAT.REPORT.CREATE";
    public const string ModerationView = "CHAT.MODERATION.VIEW";
    public const string ModerationManage = "CHAT.MODERATION.MANAGE";
    public const string ConfigManage = "CHAT.CONFIG.MANAGE";
    public const string AuditView = "CHAT.AUDIT.VIEW";
}
