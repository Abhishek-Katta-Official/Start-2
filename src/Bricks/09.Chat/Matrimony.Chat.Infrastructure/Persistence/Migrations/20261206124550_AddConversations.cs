using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Chat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConversations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_Status",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.CreateSequence(
                name: "ConversationNumbers",
                schema: "communication");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "communication",
                table: "ChatMessages",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<string>(
                name: "ClientMessageId",
                schema: "communication",
                table: "ChatMessages",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ConversationId",
                schema: "communication",
                table: "ChatMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EditedOn",
                schema: "communication",
                table: "ChatMessages",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MessageType",
                schema: "communication",
                table: "ChatMessages",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "SenderMemberUserId",
                schema: "communication",
                table: "ChatMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SenderUserId",
                schema: "communication",
                table: "ChatMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SentOn",
                schema: "communication",
                table: "ChatMessages",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<long>(
                name: "Sequence",
                schema: "communication",
                table: "ChatMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "Text",
                schema: "communication",
                table: "ChatMessages",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChatOutboxMessages",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderMemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipientMemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    LastError = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatReportReferences",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SafetyReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatReportReferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConversationPreferences",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastReadSequence = table.Column<long>(type: "bigint", nullable: false),
                    LastReadOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UnreadCount = table.Column<int>(type: "int", nullable: false),
                    IsMuted = table.Column<bool>(type: "bit", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false),
                    IsPinned = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConversationNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MemberAUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberBUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StatusReason = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    OpenedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OpenedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastSequence = table.Column<long>(type: "bigint", nullable: false),
                    LastMessageOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastMessagePreview = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ClosedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConversationStatusHistory",
                schema: "communication",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ToStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationStatusHistory", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ConversationId_SenderUserId_ClientMessageId",
                schema: "communication",
                table: "ChatMessages",
                columns: new[] { "ConversationId", "SenderUserId", "ClientMessageId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ConversationId_Sequence",
                schema: "communication",
                table: "ChatMessages",
                columns: new[] { "ConversationId", "Sequence" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ChatOutboxMessages_PublishedOn_OccurredOn",
                schema: "communication",
                table: "ChatOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatReportReferences_ConversationId",
                schema: "communication",
                table: "ChatReportReferences",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatReportReferences_SafetyReportId",
                schema: "communication",
                table: "ChatReportReferences",
                column: "SafetyReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationPreferences_ConversationId_MemberUserId",
                schema: "communication",
                table: "ConversationPreferences",
                columns: new[] { "ConversationId", "MemberUserId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationPreferences_MemberUserId",
                schema: "communication",
                table: "ConversationPreferences",
                column: "MemberUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_MemberAUserId_MemberBUserId",
                schema: "communication",
                table: "Conversations",
                columns: new[] { "MemberAUserId", "MemberBUserId" },
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] <> 'Closed'");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationStatusHistory_ConversationId_ChangedOn",
                schema: "communication",
                table: "ConversationStatusHistory",
                columns: new[] { "ConversationId", "ChangedOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatOutboxMessages",
                schema: "communication");

            migrationBuilder.DropTable(
                name: "ChatReportReferences",
                schema: "communication");

            migrationBuilder.DropTable(
                name: "ConversationPreferences",
                schema: "communication");

            migrationBuilder.DropTable(
                name: "Conversations",
                schema: "communication");

            migrationBuilder.DropTable(
                name: "ConversationStatusHistory",
                schema: "communication");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_ConversationId_SenderUserId_ClientMessageId",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_ConversationId_Sequence",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "ClientMessageId",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "ConversationId",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "EditedOn",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "MessageType",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "SenderMemberUserId",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "SenderUserId",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "SentOn",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Sequence",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Text",
                schema: "communication",
                table: "ChatMessages");

            migrationBuilder.DropSequence(
                name: "ConversationNumbers",
                schema: "communication");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "communication",
                table: "ChatMessages",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_Status",
                schema: "communication",
                table: "ChatMessages",
                column: "Status");
        }
    }
}
