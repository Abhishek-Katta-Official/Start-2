using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchmakerNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "notification",
                table: "NotificationTemplates",
                columns: new[] { "Id", "AllowedVariablesJson", "BodyTemplate", "Channel", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "EffectiveFrom", "IsDeleted", "Locale", "Status", "SubjectTemplate", "TemplateCode", "UpdatedBy", "UpdatedOn", "Version" },
                values: new object[,]
                {
                    { new Guid("04c5a8bc-fae1-51fd-b845-323a1f19f8ea"), "[\"displayName\"]", "<p>Your matchmaker recorded what you allowed them to do. If this is not right, withdraw it now.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your permission was recorded", "matchmaker.permission_recorded", null, null, 1 },
                    { new Guid("1bbe0484-ade2-5d4e-8343-939f36f998d4"), "[\"displayName\"]", "Your matchmaker no longer looks after you. What you allowed them has ended.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "matchmaker.ended", null, null, 1 },
                    { new Guid("38f0bb46-09aa-5b9f-af49-ef53b39a74c0"), "[\"displayName\"]", "Your matchmaker chose a profile for you. Tell them what you think.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A match to look at", "matchmaker.proposal", null, null, 1 },
                    { new Guid("4ff4917a-04cd-51a5-962b-bef52a54c28b"), "[\"displayName\"]", "{{displayName}} chose a profile for you. Tell them what you think.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A match to look at", "matchmaker.proposal", null, null, 1 },
                    { new Guid("6f4f02b0-3608-5f6a-9d22-65f97cf386ff"), "[\"displayName\"]", "{{displayName}} now looks after you. You decide what they may do for you.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a matchmaker", "matchmaker.assigned", null, null, 1 },
                    { new Guid("93edf89e-3fa5-53e3-ae1c-e67aa8f909fd"), "[\"displayName\"]", "A matchmaker now looks after you. You decide what they may do for you.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a matchmaker", "matchmaker.assigned", null, null, 1 },
                    { new Guid("9c6fa074-e5c2-553e-a64a-d1a793fd950b"), "[\"displayName\"]", "A matchmaker now looks after you. You decide what they may do for you.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "matchmaker.assigned", null, null, 1 },
                    { new Guid("9d0819bb-95b6-5c2c-aa22-d9f1339d4d6f"), "[\"displayName\"]", "Your matchmaker recorded what you allowed them to do. If this is not right, withdraw it now.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "matchmaker.permission_recorded", null, null, 1 },
                    { new Guid("bb20ac5f-0d61-5055-b626-28c92b335b76"), "[\"displayName\"]", "<p>A matchmaker now looks after you. You decide what they may do for you.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a matchmaker", "matchmaker.assigned", null, null, 1 },
                    { new Guid("cbdc45ba-2604-5ddc-b2b1-9fc73aff7172"), "[\"displayName\"]", "Your matchmaker no longer looks after you. What you allowed them has ended.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your matchmaker has changed", "matchmaker.ended", null, null, 1 },
                    { new Guid("ced192bc-56c1-58d5-a545-0b39488e8387"), "[\"displayName\"]", "<p>Your matchmaker no longer looks after you. What you allowed them has ended.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your matchmaker has changed", "matchmaker.ended", null, null, 1 },
                    { new Guid("e42c1c13-4e5d-599c-84f7-f5a157764707"), "[\"displayName\"]", "Your matchmaker chose a profile for you. Tell them what you think.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "matchmaker.proposal", null, null, 1 },
                    { new Guid("ea750e7b-dd44-5b37-9957-5d3201ce182b"), "[\"displayName\"]", "{{displayName}} recorded what you allowed them to do. If this is not right, withdraw it now.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your permission was recorded", "matchmaker.permission_recorded", null, null, 1 },
                    { new Guid("ed474e76-41f8-54f4-a3ef-2ce7f16ee197"), "[\"displayName\"]", "Your matchmaker no longer looks after you. What you allowed them has ended.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your matchmaker has changed", "matchmaker.ended", null, null, 1 },
                    { new Guid("f2d20dea-46a5-5023-ab3d-405e5b7462ab"), "[\"displayName\"]", "<p>Your matchmaker chose a profile for you. Tell them what you think.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A match to look at", "matchmaker.proposal", null, null, 1 },
                    { new Guid("fae5a4af-d7c8-519c-b641-470754dc357f"), "[\"displayName\"]", "Your matchmaker recorded what you allowed them to do. If this is not right, withdraw it now.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your permission was recorded", "matchmaker.permission_recorded", null, null, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("04c5a8bc-fae1-51fd-b845-323a1f19f8ea"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("1bbe0484-ade2-5d4e-8343-939f36f998d4"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("38f0bb46-09aa-5b9f-af49-ef53b39a74c0"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("4ff4917a-04cd-51a5-962b-bef52a54c28b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("6f4f02b0-3608-5f6a-9d22-65f97cf386ff"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("93edf89e-3fa5-53e3-ae1c-e67aa8f909fd"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("9c6fa074-e5c2-553e-a64a-d1a793fd950b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("9d0819bb-95b6-5c2c-aa22-d9f1339d4d6f"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("bb20ac5f-0d61-5055-b626-28c92b335b76"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("cbdc45ba-2604-5ddc-b2b1-9fc73aff7172"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ced192bc-56c1-58d5-a545-0b39488e8387"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("e42c1c13-4e5d-599c-84f7-f5a157764707"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ea750e7b-dd44-5b37-9957-5d3201ce182b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ed474e76-41f8-54f4-a3ef-2ce7f16ee197"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("f2d20dea-46a5-5023-ab3d-405e5b7462ab"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("fae5a4af-d7c8-519c-b641-470754dc357f"));
        }
    }
}
