using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationGrouping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserNotifications_RecipientUserId_CreatedOn",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_NotificationDeliveries_NotificationId_Channel",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.AddColumn<int>(
                name: "GroupCount",
                schema: "notification",
                table: "UserNotifications",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "GroupKey",
                schema: "notification",
                table: "UserNotifications",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastOccurredOn",
                schema: "notification",
                table: "UserNotifications",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<Guid>(
                name: "MergedIntoNotificationId",
                schema: "notification",
                table: "NotificationInboxEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Occurrence",
                schema: "notification",
                table: "NotificationDeliveries",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql("UPDATE [notification].[UserNotifications] SET [LastOccurredOn] = [CreatedOn]");

            migrationBuilder.InsertData(
                schema: "notification",
                table: "NotificationTemplates",
                columns: new[] { "Id", "AllowedVariablesJson", "BodyTemplate", "Channel", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "EffectiveFrom", "IsDeleted", "Locale", "Status", "SubjectTemplate", "TemplateCode", "UpdatedBy", "UpdatedOn", "Version" },
                values: new object[,]
                {
                    { new Guid("06f6a9af-0fc5-5492-a9e3-beae5fbf0428"), "[\"groupCount\"]", "Open your photo requests to answer them.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} photo requests", "profile.photo_request.grouped", null, null, 1 },
                    { new Guid("2e1c30e8-2db4-5a10-8f46-7457f77df9ab"), "[\"groupCount\"]", "Open your interests to see who would like to connect.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "interest.received.grouped", null, null, 1 },
                    { new Guid("30d39826-c9c4-5f31-b31c-4a9525089b36"), "[\"groupCount\"]", "Open your photo requests to answer them.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "profile.photo_request.grouped", null, null, 1 },
                    { new Guid("31c78c8c-a934-5fc0-9986-25086e73fc74"), "[\"groupCount\"]", "New messages from a connection.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "chat.message_received.grouped", null, null, 1 },
                    { new Guid("4ebef852-bd8a-5bd2-a359-987b561ab23f"), "[\"groupCount\"]", "Open your interests to see who would like to connect.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new interests", "interest.received.grouped", null, null, 1 },
                    { new Guid("b21f90e7-362c-5f68-bd3c-f54c4527eb50"), "[\"groupCount\"]", "Open your interests to see who would like to connect.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new interests", "interest.received.grouped", null, null, 1 },
                    { new Guid("b4018e77-cd69-50f1-81fb-a5c726cd48ad"), "[\"groupCount\"]", "<p>Open your photo requests to answer them.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} photo requests", "profile.photo_request.grouped", null, null, 1 },
                    { new Guid("bdcad8c4-def6-542f-96ed-40f1d5a7fd43"), "[\"groupCount\"]", "<p>Open your interests to see who would like to connect.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new interests", "interest.received.grouped", null, null, 1 },
                    { new Guid("d5fdb42b-7c30-5ec3-8be1-91b90bd6d91b"), "[\"groupCount\"]", "Open your photo requests to answer them.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} photo requests", "profile.photo_request.grouped", null, null, 1 },
                    { new Guid("d79794ed-efec-5f3d-95b1-9247c8ea13c8"), "[\"groupCount\"]", "New messages from a connection.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new messages", "chat.message_received.grouped", null, null, 1 },
                    { new Guid("f90684cd-f99d-56be-ba6a-ebeea27429da"), "[\"groupCount\"]", "<p>New messages from a connection.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new messages", "chat.message_received.grouped", null, null, 1 },
                    { new Guid("fb2c453c-52d6-582d-bcc8-7ab5574469bd"), "[\"groupCount\"]", "New messages from a connection.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have {{groupCount}} new messages", "chat.message_received.grouped", null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_OpenGroup",
                schema: "notification",
                table: "UserNotifications",
                columns: new[] { "RecipientUserId", "TypeCode", "GroupKey" },
                unique: true,
                filter: "[GroupKey] IS NOT NULL AND [IsInApp] = 1 AND [ReadOn] IS NULL AND [DismissedOn] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_RecipientUserId_LastOccurredOn",
                schema: "notification",
                table: "UserNotifications",
                columns: new[] { "RecipientUserId", "LastOccurredOn" },
                descending: new[] { false, true },
                filter: "[IsInApp] = 1 AND [DismissedOn] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationDeliveries_NotificationId_Channel_Occurrence",
                schema: "notification",
                table: "NotificationDeliveries",
                columns: new[] { "NotificationId", "Channel", "Occurrence" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserNotifications_OpenGroup",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_UserNotifications_RecipientUserId_LastOccurredOn",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropIndex(
                name: "IX_NotificationDeliveries_NotificationId_Channel_Occurrence",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("06f6a9af-0fc5-5492-a9e3-beae5fbf0428"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("2e1c30e8-2db4-5a10-8f46-7457f77df9ab"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("30d39826-c9c4-5f31-b31c-4a9525089b36"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("31c78c8c-a934-5fc0-9986-25086e73fc74"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("4ebef852-bd8a-5bd2-a359-987b561ab23f"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("b21f90e7-362c-5f68-bd3c-f54c4527eb50"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("b4018e77-cd69-50f1-81fb-a5c726cd48ad"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("bdcad8c4-def6-542f-96ed-40f1d5a7fd43"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("d5fdb42b-7c30-5ec3-8be1-91b90bd6d91b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("d79794ed-efec-5f3d-95b1-9247c8ea13c8"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("f90684cd-f99d-56be-ba6a-ebeea27429da"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("fb2c453c-52d6-582d-bcc8-7ab5574469bd"));

            migrationBuilder.DropColumn(
                name: "GroupCount",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "GroupKey",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "LastOccurredOn",
                schema: "notification",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "MergedIntoNotificationId",
                schema: "notification",
                table: "NotificationInboxEntries");

            migrationBuilder.DropColumn(
                name: "Occurrence",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_RecipientUserId_CreatedOn",
                schema: "notification",
                table: "UserNotifications",
                columns: new[] { "RecipientUserId", "CreatedOn" },
                filter: "[DismissedOn] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationDeliveries_NotificationId_Channel",
                schema: "notification",
                table: "NotificationDeliveries",
                columns: new[] { "NotificationId", "Channel" },
                unique: true);
        }
    }
}
