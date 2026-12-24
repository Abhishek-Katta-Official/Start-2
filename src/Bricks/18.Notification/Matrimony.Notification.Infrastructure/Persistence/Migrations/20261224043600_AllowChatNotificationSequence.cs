using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AllowChatNotificationSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("1cf8a318-fe79-5970-9a75-8f05cccc8f3e"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\",\"sequence\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("83afa9b0-7654-5c4c-9cf2-0b9b31a4f30d"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\",\"sequence\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("a2b3f5c3-11da-5299-98ae-d133c9b8b15c"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\",\"sequence\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("e73b20d1-3eb6-5b06-880f-9b2a0d1f9d5b"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\",\"sequence\"]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("1cf8a318-fe79-5970-9a75-8f05cccc8f3e"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("83afa9b0-7654-5c4c-9cf2-0b9b31a4f30d"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("a2b3f5c3-11da-5299-98ae-d133c9b8b15c"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\"]");

            migrationBuilder.UpdateData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("e73b20d1-3eb6-5b06-880f-9b2a0d1f9d5b"),
                column: "AllowedVariablesJson",
                value: "[\"conversationId\"]");
        }
    }
}
