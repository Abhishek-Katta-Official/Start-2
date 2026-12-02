using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProfilePermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "Permissions",
                columns: new[] { "Id", "Action", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "Description", "IsActive", "IsDeleted", "IsHighPrivilege", "IsSystemPermission", "ModuleCode", "Name", "Resource", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"), "MODERATE", "PROFILE.DOCUMENT.MODERATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Approve or reject supporting documents.", true, false, false, true, "PROFILE", "Review profile documents", "DOCUMENT", null, null },
                    { new Guid("1fa97ef1-bf2c-280d-dc47-ac3a9d334ce9"), "VIEW", "PROFILE.FIELD.SENSITIVE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See private fields such as date of birth, caste and contact details.", true, false, true, true, "PROFILE", "View sensitive profile fields", "FIELD", null, null },
                    { new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), "UPLOAD", "PROFILE.MEDIA.UPLOAD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Upload photos for a member.", true, false, false, true, "PROFILE", "Upload profile photos", "MEDIA", null, null },
                    { new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), "DELETE", "PROFILE.MEDIA.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Remove a member's photos.", true, false, false, true, "PROFILE", "Delete profile photos", "MEDIA", null, null },
                    { new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), "CREATE", "PROFILE.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create a matrimonial profile for a member.", true, false, false, true, "PROFILE", "Create profiles", "PROFILE", null, null },
                    { new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"), "PUBLISH", "PROFILE.PUBLISH", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Publish an approved profile again.", true, false, false, true, "PROFILE", "Publish profiles", "PROFILE", null, null },
                    { new Guid("58a73df8-c7bf-d7f5-bee7-89b19982f2d3"), "RESTORE", "PROFILE.VERSION.RESTORE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Restore an earlier version of a profile as a new version.", true, false, true, true, "PROFILE", "Restore profile versions", "VERSION", null, null },
                    { new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), "PREVIEW", "PROFILE.PREVIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See a profile as other members see it.", true, false, false, true, "PROFILE", "Preview profiles", "PROFILE", null, null },
                    { new Guid("6c6ad1b7-0aa5-bffc-b491-1f9870a2fcc3"), "RESTORE", "PROFILE.RESTORE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Bring an archived profile back.", true, false, true, true, "PROFILE", "Restore archived profiles", "PROFILE", null, null },
                    { new Guid("78bc53b1-5841-2565-d268-811cce62c240"), "ARCHIVE", "PROFILE.ARCHIVE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Archive a profile that is no longer active.", true, false, true, true, "PROFILE", "Archive profiles", "PROFILE", null, null },
                    { new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), "UPDATE", "PROFILE.UPDATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change permitted profile sections of members in your scope.", true, false, false, true, "PROFILE", "Update profiles", "PROFILE", null, null },
                    { new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), "UPLOAD", "PROFILE.DOCUMENT.UPLOAD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Upload supporting documents for a member.", true, false, false, true, "PROFILE", "Upload profile documents", "DOCUMENT", null, null },
                    { new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"), "MODERATE", "PROFILE.MEDIA.MODERATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Approve or reject uploaded photos.", true, false, false, true, "PROFILE", "Moderate photos", "MEDIA", null, null },
                    { new Guid("a3f51487-23d1-c97d-53c8-5b224936e2db"), "MANAGE", "PROFILE.CONFIG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change profile field labels, visibility, requirements and limits.", true, false, true, true, "PROFILE", "Configure profile fields", "CONFIG", null, null },
                    { new Guid("be74cb74-f532-dc75-3b13-a0514c364165"), "UNPUBLISH", "PROFILE.UNPUBLISH", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Hide a profile from discovery for safety or policy reasons.", true, false, true, true, "PROFILE", "Unpublish profiles", "PROFILE", null, null },
                    { new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), "VIEW", "PROFILE.HISTORY.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See the version history of a profile.", true, false, false, true, "PROFILE", "View profile versions", "HISTORY", null, null },
                    { new Guid("c2f2d3ab-8cda-e845-71f3-bff4676420cc"), "DELETE", "PROFILE.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Request or run the profile deletion workflow.", true, false, true, true, "PROFILE", "Delete profiles", "PROFILE", null, null },
                    { new Guid("c362830c-1a3d-dc17-bbb9-071aec329f66"), "VIEW", "PROFILE.DOCUMENT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Open private supporting documents.", true, false, true, true, "PROFILE", "View profile documents", "DOCUMENT", null, null },
                    { new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), "VIEW", "PROFILE.MEDIA.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See every photo of a profile, including pending and private ones.", true, false, false, true, "PROFILE", "View profile photos", "MEDIA", null, null },
                    { new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), "VIEW", "PROFILE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Open member profiles, including unpublished ones, within your scope.", true, false, false, true, "PROFILE", "View profiles", "PROFILE", null, null },
                    { new Guid("f58f41d3-2661-6b97-72d9-ba02be351ffb"), "VIEW", "PROFILE.CONFIG.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See profile field configuration.", true, false, false, true, "PROFILE", "View profile field settings", "CONFIG", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("039459e5-3ebc-32d2-a28f-b25742b8481c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("05e2484f-48f7-32be-0a35-2869bb739bf2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("0cd829eb-d284-6b10-fafe-5afc4aa4d16a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("0d249972-3956-1feb-9f66-f3fdf18abc1d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("0d5f2178-942b-2b57-78da-0bf7b6638acd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("1232688d-e018-faf0-4d06-1b26007226b1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("155c7085-bf2e-0618-1882-cc46949f7460"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("15c7ace6-4957-3262-1d2f-8ce741e80341"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("16311690-ec52-a6bc-1055-7e672ceccfb1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("be74cb74-f532-dc75-3b13-a0514c364165"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("1978735b-62f0-bcf7-9e6a-e5b64652afdc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6c6ad1b7-0aa5-bffc-b491-1f9870a2fcc3"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("201fd8c2-b076-2bcb-e496-aea5f0520c81"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("20eb43b5-37b3-9f54-a16a-ec004dfe36c1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f58f41d3-2661-6b97-72d9-ba02be351ffb"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("279165db-d72f-348d-6abd-af1fa97f825c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("2803b7f6-4ee6-95c3-659e-8e704a3f5b78"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("2fdb4403-65a3-d517-98a2-b0d5eafbef72"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("32d6341a-01af-cbc9-dcbf-a5aa2c5ce532"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("78bc53b1-5841-2565-d268-811cce62c240"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("3e9e4f9b-a396-9c1b-9c18-e8d50353bc39"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f58f41d3-2661-6b97-72d9-ba02be351ffb"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("42711320-f78f-42d8-28cf-60e587053137"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1fa97ef1-bf2c-280d-dc47-ac3a9d334ce9"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("4678db34-137d-db7d-fe09-873866b8952d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("4a977662-dff1-e054-f35f-b5107b2f8862"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("4b5866b1-29e9-bf21-3c6f-23f1800d55a0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f58f41d3-2661-6b97-72d9-ba02be351ffb"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("5036d568-db47-a572-f223-1e17efdd0605"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("78bc53b1-5841-2565-d268-811cce62c240"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("5100405e-3098-3e53-8df2-1e308975087f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("53d9eb47-c279-ced8-4dff-83a8f7ab2334"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("556a36e4-b367-658e-ca1a-7f5d5f3cca65"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("5a1a3659-04a8-8997-022d-35577d67ca8e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("5c2a5689-6c97-716d-5ebd-f547811a2a21"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("5d4f9060-4649-ca97-62bc-3dac2b7943cc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("5e02a6e2-518c-e17f-c393-f411b912b910"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("60968cdb-46bd-9aba-19ca-5af87576f141"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("6896c7b1-1d1a-0d44-909e-8f1ee76d6f55"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("690257cf-a071-cb23-b867-c3b92ca4039b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("6d27cf89-4f34-286e-b19c-f9a0146bf2ee"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("58a73df8-c7bf-d7f5-bee7-89b19982f2d3"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6d34c882-5c59-2478-042a-2995f9eddb8a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6d451d50-64a8-9b53-054f-c5e12c0a2d0c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c2f2d3ab-8cda-e845-71f3-bff4676420cc"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6e89efaf-ed0a-9ef4-bec7-d7696245f218"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("71ba13b2-93fa-f910-c046-7aa1fa9a448f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a3f51487-23d1-c97d-53c8-5b224936e2db"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("77acc12e-b262-e9c6-42d0-3ccdbfac89f0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("7e4db337-f574-f0e8-a513-b7855a93a831"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("825be357-7906-dfcc-ae11-e94a0d31a74d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c362830c-1a3d-dc17-bbb9-071aec329f66"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("84604c3c-c255-0f0b-0b88-9deab673fc4c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("85c7d41e-69c2-63a1-b281-9f1dd194439d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("87874b1c-a427-b6bb-be14-4a7f43ab7cbd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("8a9c2198-eb64-5e39-61fa-63431eab4a89"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c362830c-1a3d-dc17-bbb9-071aec329f66"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("8ef91627-f9d8-bdc8-6e81-9758f4afa166"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c362830c-1a3d-dc17-bbb9-071aec329f66"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("8fb0eb56-ab75-1b6b-3a29-a3da3eae1283"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("95f551fa-5ea4-4d2a-0590-4bcc22ea25c5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("966fdf62-d9a7-bb1c-f3ef-0aa7d9ae454a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("97bf5328-8b18-786a-923b-21553c90a3a0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("9945d1f8-9884-9466-78f8-78e216530962"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("be74cb74-f532-dc75-3b13-a0514c364165"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("a07eb6e0-2fd0-c38d-5611-c941e29e44be"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("a9130c90-f2d0-6cbc-b439-f09e3874c649"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("a9fdcfff-af94-cc2d-6420-42eb6968041b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a3f51487-23d1-c97d-53c8-5b224936e2db"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ad713c77-0931-ae8b-b7ba-d136fca7756d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ae21c6ca-46ad-cd5e-e8d1-2904703e27f3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("bc2967ce-3815-7241-a566-e3b610717c1c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("bc4fa2d2-e6fa-962c-3558-bf7ef8f6b8fb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("58a73df8-c7bf-d7f5-bee7-89b19982f2d3"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("c223b354-2d37-abb0-2127-bdc9416a497b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("c7e0efe4-e533-6bce-243f-ceee23d33451"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1fa97ef1-bf2c-280d-dc47-ac3a9d334ce9"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("cc872aad-5273-19bb-91db-0a80f1fce285"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d23ce143-ee6f-d1e2-06f1-d30e739b2347"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("d54bee64-4811-c46e-8d1a-2ce7d22e3d98"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("58a73df8-c7bf-d7f5-bee7-89b19982f2d3"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("da2c54a8-4c35-12ae-fcf8-18548d3a8335"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("dcc65912-9d42-dbf2-9b43-5ac3cc5969fc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("be74cb74-f532-dc75-3b13-a0514c364165"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("e0008a60-02e7-9d88-54bc-be32b8672565"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("e0b8d48a-6a78-e3a9-6634-eefd5ef065f8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("e1724574-c1d3-801d-2be3-c21f5514839e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("e49f2ec3-35af-af56-7ff7-4265758740f0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("e643a06e-13c2-0272-1ab3-14ec08b11d5e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("e6582e13-573c-490e-7e8d-576317cd2bb9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("e81b7e2c-1e96-4fe4-cd35-3ce3c872d2d2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6c6ad1b7-0aa5-bffc-b491-1f9870a2fcc3"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("e97de2db-d81d-2a60-3a76-20319dab4265"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("be74cb74-f532-dc75-3b13-a0514c364165"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("e9a25dc5-843d-c444-0af4-38e7c8f196d0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("ea918cd3-1a61-7e23-701c-f8ba70fa8a63"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("f056824a-221e-5e68-aa86-f66f04d50d88"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("78bc53b1-5841-2565-d268-811cce62c240"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("f30e2539-a2a4-6b16-5833-aee455995151"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("f3f62709-201c-d946-1332-93fe2cd705ae"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("f57d0a09-e23a-d70d-4d08-ec20b9a7e154"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("f6c02049-66f1-4a74-ec59-b12439732717"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6c6ad1b7-0aa5-bffc-b491-1f9870a2fcc3"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("f9184368-7b7d-47ba-5f78-0b95f1a38fbf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("f9cb7d45-f61c-e3c4-15ee-96436433d263"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("fa960d47-64a2-9c8f-9704-070cfb0a72e3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1fa97ef1-bf2c-280d-dc47-ac3a9d334ce9"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("fb0ae1d8-c7b3-d84c-f1dc-2b0943d74b75"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("fccd9896-acc8-a2c5-983a-52b6f0b39eea"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("fd169e25-14f8-5cec-521c-50cfbea9c1d1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0c466edb-33c8-e335-d00b-b65115f7326b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1fa97ef1-bf2c-280d-dc47-ac3a9d334ce9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("281e41ad-c31d-6bcc-495f-5925fea73fce"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("284455a8-f0d7-f899-96c0-f4fb51b3c511"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("4606b213-d682-b02a-7c6c-c4511bc3f9d2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("54bc2665-9e9c-00c7-3a76-1b2e8be06bca"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("58a73df8-c7bf-d7f5-bee7-89b19982f2d3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("6bed1994-4554-15d9-990b-ce759bae36ca"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("6c6ad1b7-0aa5-bffc-b491-1f9870a2fcc3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("78bc53b1-5841-2565-d268-811cce62c240"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("7c80ac39-9eed-3971-0ced-36fe3f15e8b1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("7dbd9c0f-4f7e-c4c3-1343-cdabc66c855a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("983b08dd-475f-62f5-797f-c339c8977cc2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a3f51487-23d1-c97d-53c8-5b224936e2db"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("be74cb74-f532-dc75-3b13-a0514c364165"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("c0639627-43ec-a07e-fbe7-d999bb5ea5af"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("c2f2d3ab-8cda-e845-71f3-bff4676420cc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("c362830c-1a3d-dc17-bbb9-071aec329f66"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("df33b01a-b4ab-7823-bc18-0e25518648ea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ec498b94-845a-7b8e-71f3-b5e3bc21492d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("f58f41d3-2661-6b97-72d9-ba02be351ffb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("039459e5-3ebc-32d2-a28f-b25742b8481c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("05e2484f-48f7-32be-0a35-2869bb739bf2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0cd829eb-d284-6b10-fafe-5afc4aa4d16a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0d249972-3956-1feb-9f66-f3fdf18abc1d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0d5f2178-942b-2b57-78da-0bf7b6638acd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1232688d-e018-faf0-4d06-1b26007226b1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("155c7085-bf2e-0618-1882-cc46949f7460"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("15c7ace6-4957-3262-1d2f-8ce741e80341"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("16311690-ec52-a6bc-1055-7e672ceccfb1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1978735b-62f0-bcf7-9e6a-e5b64652afdc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("201fd8c2-b076-2bcb-e496-aea5f0520c81"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("20eb43b5-37b3-9f54-a16a-ec004dfe36c1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("279165db-d72f-348d-6abd-af1fa97f825c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2803b7f6-4ee6-95c3-659e-8e704a3f5b78"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2fdb4403-65a3-d517-98a2-b0d5eafbef72"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("32d6341a-01af-cbc9-dcbf-a5aa2c5ce532"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3e9e4f9b-a396-9c1b-9c18-e8d50353bc39"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("42711320-f78f-42d8-28cf-60e587053137"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4678db34-137d-db7d-fe09-873866b8952d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4a977662-dff1-e054-f35f-b5107b2f8862"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4b5866b1-29e9-bf21-3c6f-23f1800d55a0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5036d568-db47-a572-f223-1e17efdd0605"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5100405e-3098-3e53-8df2-1e308975087f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("53d9eb47-c279-ced8-4dff-83a8f7ab2334"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("556a36e4-b367-658e-ca1a-7f5d5f3cca65"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5a1a3659-04a8-8997-022d-35577d67ca8e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5c2a5689-6c97-716d-5ebd-f547811a2a21"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5d4f9060-4649-ca97-62bc-3dac2b7943cc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5e02a6e2-518c-e17f-c393-f411b912b910"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("60968cdb-46bd-9aba-19ca-5af87576f141"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6896c7b1-1d1a-0d44-909e-8f1ee76d6f55"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("690257cf-a071-cb23-b867-c3b92ca4039b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6d27cf89-4f34-286e-b19c-f9a0146bf2ee"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6d34c882-5c59-2478-042a-2995f9eddb8a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6d451d50-64a8-9b53-054f-c5e12c0a2d0c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6e89efaf-ed0a-9ef4-bec7-d7696245f218"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("71ba13b2-93fa-f910-c046-7aa1fa9a448f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("77acc12e-b262-e9c6-42d0-3ccdbfac89f0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7e4db337-f574-f0e8-a513-b7855a93a831"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("825be357-7906-dfcc-ae11-e94a0d31a74d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("84604c3c-c255-0f0b-0b88-9deab673fc4c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("85c7d41e-69c2-63a1-b281-9f1dd194439d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("87874b1c-a427-b6bb-be14-4a7f43ab7cbd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8a9c2198-eb64-5e39-61fa-63431eab4a89"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8ef91627-f9d8-bdc8-6e81-9758f4afa166"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8fb0eb56-ab75-1b6b-3a29-a3da3eae1283"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("95f551fa-5ea4-4d2a-0590-4bcc22ea25c5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("966fdf62-d9a7-bb1c-f3ef-0aa7d9ae454a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("97bf5328-8b18-786a-923b-21553c90a3a0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9945d1f8-9884-9466-78f8-78e216530962"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a07eb6e0-2fd0-c38d-5611-c941e29e44be"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a9130c90-f2d0-6cbc-b439-f09e3874c649"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a9fdcfff-af94-cc2d-6420-42eb6968041b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ad713c77-0931-ae8b-b7ba-d136fca7756d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ae21c6ca-46ad-cd5e-e8d1-2904703e27f3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bc2967ce-3815-7241-a566-e3b610717c1c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bc4fa2d2-e6fa-962c-3558-bf7ef8f6b8fb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c223b354-2d37-abb0-2127-bdc9416a497b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c7e0efe4-e533-6bce-243f-ceee23d33451"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("cc872aad-5273-19bb-91db-0a80f1fce285"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d23ce143-ee6f-d1e2-06f1-d30e739b2347"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d54bee64-4811-c46e-8d1a-2ce7d22e3d98"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("da2c54a8-4c35-12ae-fcf8-18548d3a8335"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dcc65912-9d42-dbf2-9b43-5ac3cc5969fc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e0008a60-02e7-9d88-54bc-be32b8672565"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e0b8d48a-6a78-e3a9-6634-eefd5ef065f8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e1724574-c1d3-801d-2be3-c21f5514839e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e49f2ec3-35af-af56-7ff7-4265758740f0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e643a06e-13c2-0272-1ab3-14ec08b11d5e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e6582e13-573c-490e-7e8d-576317cd2bb9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e81b7e2c-1e96-4fe4-cd35-3ce3c872d2d2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e97de2db-d81d-2a60-3a76-20319dab4265"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e9a25dc5-843d-c444-0af4-38e7c8f196d0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ea918cd3-1a61-7e23-701c-f8ba70fa8a63"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f056824a-221e-5e68-aa86-f66f04d50d88"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f30e2539-a2a4-6b16-5833-aee455995151"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f3f62709-201c-d946-1332-93fe2cd705ae"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f57d0a09-e23a-d70d-4d08-ec20b9a7e154"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f6c02049-66f1-4a74-ec59-b12439732717"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f9184368-7b7d-47ba-5f78-0b95f1a38fbf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f9cb7d45-f61c-e3c4-15ee-96436433d263"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fa960d47-64a2-9c8f-9704-070cfb0a72e3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fb0ae1d8-c7b3-d84c-f1dc-2b0943d74b75"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fccd9896-acc8-a2c5-983a-52b6f0b39eea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fd169e25-14f8-5cec-521c-50cfbea9c1d1"));
        }
    }
}
