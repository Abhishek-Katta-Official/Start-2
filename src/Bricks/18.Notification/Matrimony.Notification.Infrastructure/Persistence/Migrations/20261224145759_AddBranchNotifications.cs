using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchNotifications : Migration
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
                    { new Guid("0194ea5b-08e8-5fc4-8060-3a63c8f3ab29"), "[\"branchName\"]", "Your bureau asked to move you to another branch. You can stay where you are.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "branch.move_asked", null, null, 1 },
                    { new Guid("0233708c-89d6-5426-8a9e-a83d1ed1ee5b"), "[\"branchName\"]", "Your bureau asked to move you to {{branchName}}. You can stay where you are.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your bureau wants to move you", "branch.move_asked", null, null, 1 },
                    { new Guid("0e00475c-5321-572f-bf11-922d621d7d1d"), "[\"branchName\"]", "Your bureau asked to move you to another branch. You can stay where you are.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your bureau wants to move you", "branch.move_asked", null, null, 1 },
                    { new Guid("225445b7-ca37-59fd-b685-f0113cb4c7e8"), "[\"branchName\"]", "Your membership is now at another branch. Your earlier matchmaker and what you allowed them has ended.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "branch.moved", null, null, 1 },
                    { new Guid("2a7b317e-8d52-55d2-ba35-ba8f6782fd21"), "[\"branchName\"]", "<p>Your bureau asked to move you to another branch. You can stay where you are.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your bureau wants to move you", "branch.move_asked", null, null, 1 },
                    { new Guid("3101fe43-cf83-5273-9411-ab42779d000e"), "[\"branchName\"]", "<p>Your membership is now at another branch. Your earlier matchmaker and what you allowed them has ended.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a new branch", "branch.moved", null, null, 1 },
                    { new Guid("b9667c71-5a0b-5357-a981-53aa3c1462a3"), "[\"branchName\"]", "Your membership is now at {{branchName}}. Your earlier matchmaker and what you allowed them has ended.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a new branch", "branch.moved", null, null, 1 },
                    { new Guid("cf7d087a-4c1e-555e-87e6-7b4d0554ef62"), "[\"branchName\"]", "Your membership is now at another branch. Your earlier matchmaker and what you allowed them has ended.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "You have a new branch", "branch.moved", null, null, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("0194ea5b-08e8-5fc4-8060-3a63c8f3ab29"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("0233708c-89d6-5426-8a9e-a83d1ed1ee5b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("0e00475c-5321-572f-bf11-922d621d7d1d"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("225445b7-ca37-59fd-b685-f0113cb4c7e8"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("2a7b317e-8d52-55d2-ba35-ba8f6782fd21"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("3101fe43-cf83-5273-9411-ab42779d000e"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("b9667c71-5a0b-5357-a981-53aa3c1462a3"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("cf7d087a-4c1e-555e-87e6-7b4d0554ef62"));
        }
    }
}
