using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVerificationNotifications : Migration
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
                    { new Guid("15135d83-c66b-5ced-bc66-52597ef57c8c"), "[\"caseId\",\"checkName\"]", "Open your checks to see why, and to appeal or try again.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "We could not confirm a detail", "verification.not_approved", null, null, 1 },
                    { new Guid("17445823-2762-5332-8fb1-9564f1ea2e73"), "[\"caseId\",\"checkName\"]", "Open your checks to see why, and to appeal or try again.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "We could not confirm a detail", "verification.not_approved", null, null, 1 },
                    { new Guid("1f7fbb11-05c6-5736-b8bb-273fefc1e604"), "[\"caseId\",\"checkName\"]", "Open your checks to see why, and to appeal or try again.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "verification.not_approved", null, null, 1 },
                    { new Guid("20d859a6-a8c6-5159-b6ab-3d9f933f5204"), "[\"caseId\",\"checkName\"]", "<p>One of your checks no longer applies. Open your checks to see why.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check has ended", "verification.ended", null, null, 1 },
                    { new Guid("2ea69ebe-59b5-5b6d-a776-3221d1ca9ce5"), "[\"caseId\",\"checkName\"]", "<p>Open your checks to see what is missing.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check needs another document", "verification.more_information", null, null, 1 },
                    { new Guid("334594da-5a06-53bd-bddc-0b0f5ad9e90d"), "[\"caseId\",\"checkName\"]", "A detail on your profile was checked. Other members can now see it.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "verification.approved", null, null, 1 },
                    { new Guid("3d75aff9-71ba-53c6-b2dd-e283511d808f"), "[\"caseId\",\"checkName\"]", "One of your checks no longer applies. Open your checks to see why.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "verification.ended", null, null, 1 },
                    { new Guid("442143fa-59c8-5177-b253-5837ad413222"), "[\"caseId\",\"checkName\"]", "One of your checks no longer applies. Open your checks to see why.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check has ended", "verification.ended", null, null, 1 },
                    { new Guid("4b811556-5d71-52be-9623-e8321f251e6c"), "[\"caseId\",\"checkName\"]", "<p>One of your checks ends within 30 days. Ask for it again to keep it on your profile.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check ends soon", "verification.expiring", null, null, 1 },
                    { new Guid("6e2198ff-a6ec-5dcd-9ef3-f16f74b51a35"), "[\"caseId\",\"checkName\"]", "One of your checks no longer applies. Open your checks to see why.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check has ended", "verification.ended", null, null, 1 },
                    { new Guid("84ef44c7-f959-54a0-8563-dbf1d4e47a0b"), "[\"caseId\",\"checkName\"]", "Open your checks to see what is missing.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check needs another document", "verification.more_information", null, null, 1 },
                    { new Guid("94c9d202-c582-5515-b952-75350251efe0"), "[\"caseId\",\"checkName\"]", "<p>A detail on your profile was checked. Other members can now see it.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check is complete", "verification.approved", null, null, 1 },
                    { new Guid("c48e3e93-d563-5b5b-9290-bf3ea10256d6"), "[\"caseId\",\"checkName\"]", "Open your checks to see what is missing.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check needs another document", "verification.more_information", null, null, 1 },
                    { new Guid("c968fd42-2214-54ab-8570-6c8607e5ab26"), "[\"caseId\",\"checkName\"]", "One of your checks ends within 30 days. Ask for it again to keep it on your profile.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check ends soon", "verification.expiring", null, null, 1 },
                    { new Guid("d02fa78c-db95-5475-b577-168461fd23f0"), "[\"caseId\",\"checkName\"]", "A detail on your profile was checked. Other members can now see it.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check is complete", "verification.approved", null, null, 1 },
                    { new Guid("d8cb89cf-6966-50e8-a220-7b43d362f682"), "[\"caseId\",\"checkName\"]", "{{checkName}} was checked. Other members can now see it on your profile.", "InApp", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "Your check is complete", "verification.approved", null, null, 1 },
                    { new Guid("ebc230bf-0578-54b6-8726-e6646e0f22b1"), "[\"caseId\",\"checkName\"]", "<p>Open your checks to see why, and to appeal or try again.</p>", "Email", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "We could not confirm a detail", "verification.not_approved", null, null, 1 },
                    { new Guid("ee290f67-906a-57c5-8826-bf7dd680b33d"), "[\"caseId\",\"checkName\"]", "One of your checks ends within 30 days. Ask for it again to keep it on your profile.", "Push", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", "A check ends soon", "verification.expiring", null, null, 1 },
                    { new Guid("f9a5a6ab-3504-5890-b833-a8762df2986d"), "[\"caseId\",\"checkName\"]", "One of your checks ends within 30 days. Ask for it again to keep it on your profile.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "verification.expiring", null, null, 1 },
                    { new Guid("fb6eff8d-366c-5d45-92e0-88c5f47241f9"), "[\"caseId\",\"checkName\"]", "Open your checks to see what is missing.", "Sms", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, "en-IN", "Published", null, "verification.more_information", null, null, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("15135d83-c66b-5ced-bc66-52597ef57c8c"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("17445823-2762-5332-8fb1-9564f1ea2e73"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("1f7fbb11-05c6-5736-b8bb-273fefc1e604"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("20d859a6-a8c6-5159-b6ab-3d9f933f5204"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("2ea69ebe-59b5-5b6d-a776-3221d1ca9ce5"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("334594da-5a06-53bd-bddc-0b0f5ad9e90d"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("3d75aff9-71ba-53c6-b2dd-e283511d808f"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("442143fa-59c8-5177-b253-5837ad413222"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("4b811556-5d71-52be-9623-e8321f251e6c"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("6e2198ff-a6ec-5dcd-9ef3-f16f74b51a35"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("84ef44c7-f959-54a0-8563-dbf1d4e47a0b"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("94c9d202-c582-5515-b952-75350251efe0"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("c48e3e93-d563-5b5b-9290-bf3ea10256d6"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("c968fd42-2214-54ab-8570-6c8607e5ab26"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("d02fa78c-db95-5475-b577-168461fd23f0"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("d8cb89cf-6966-50e8-a220-7b43d362f682"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ebc230bf-0578-54b6-8726-e6646e0f22b1"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("ee290f67-906a-57c5-8826-bf7dd680b33d"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("f9a5a6ab-3504-5890-b833-a8762df2986d"));

            migrationBuilder.DeleteData(
                schema: "notification",
                table: "NotificationTemplates",
                keyColumn: "Id",
                keyValue: new Guid("fb6eff8d-366c-5d45-92e0-88c5f47241f9"));
        }
    }
}
