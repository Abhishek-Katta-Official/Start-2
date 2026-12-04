using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPreferencePermissions : Migration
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
                    { new Guid("03174ddb-bb7c-53d8-7afc-d356da77fa45"), "MANAGE", "PREFERENCE.CONFIG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change preference field labels, availability, modes and limits.", true, false, true, true, "PREFERENCE", "Configure preference fields", "CONFIG", null, null },
                    { new Guid("085355b2-5b87-2f44-02ec-500b868d949e"), "DELETE", "PREFERENCE.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Request deletion of a preference set.", true, false, true, true, "PREFERENCE", "Delete partner preferences", "PREFERENCE", null, null },
                    { new Guid("18dd31f5-d681-70d1-5086-997dcc0fcf1a"), "PUBLISH", "PREFERENCE.CONFIG.PUBLISH", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Publish a new preference configuration version.", true, false, true, true, "PREFERENCE", "Publish preference configuration", "CONFIG", null, null },
                    { new Guid("39983a1d-2f35-3fc9-b6aa-6ef17d6e6d23"), "VIEW", "PREFERENCE.CONFIG.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See preference field configuration.", true, false, false, true, "PREFERENCE", "View preference field settings", "CONFIG", null, null },
                    { new Guid("3b802290-19b8-3842-edb2-916256b380fd"), "REQUEST", "PREFERENCE.OVERRIDE.REQUEST", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Ask a member to consider a candidate outside a negotiable criterion.", true, false, false, true, "PREFERENCE", "Request preference exceptions", "OVERRIDE", null, null },
                    { new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), "VIEW", "PREFERENCE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Open the partner preferences of members in your scope.", true, false, false, true, "PREFERENCE", "View partner preferences", "PREFERENCE", null, null },
                    { new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), "CREATE", "PREFERENCE.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create a preference set for a member.", true, false, false, true, "PREFERENCE", "Create partner preferences", "PREFERENCE", null, null },
                    { new Guid("5d69a78c-d0cb-b786-b043-af0283e1b195"), "RESTORE", "PREFERENCE.VERSION.RESTORE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Copy an earlier preference version into the draft.", true, false, true, true, "PREFERENCE", "Restore preference versions", "VERSION", null, null },
                    { new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), "PAUSE", "PREFERENCE.PAUSE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Stop Search and Matching from using a member's preferences.", true, false, false, true, "PREFERENCE", "Pause partner preferences", "PREFERENCE", null, null },
                    { new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), "VIEW", "PREFERENCE.TEMPLATE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See published preference templates.", true, false, false, true, "PREFERENCE", "View preference templates", "TEMPLATE", null, null },
                    { new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), "VIEW", "PREFERENCE.HISTORY.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See preference versions and the change audit.", true, false, false, true, "PREFERENCE", "View preference history", "HISTORY", null, null },
                    { new Guid("97ed8824-c1f3-a3e6-90c4-efeca57022c5"), "MANAGE", "PREFERENCE.TEMPLATE.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create, change and publish preference templates.", true, false, true, true, "PREFERENCE", "Manage preference templates", "TEMPLATE", null, null },
                    { new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), "ACTIVATE", "PREFERENCE.ACTIVATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Publish a new preference version so Search and Matching use it.", true, false, false, true, "PREFERENCE", "Activate partner preferences", "PREFERENCE", null, null },
                    { new Guid("a963671d-1443-a49c-9791-5c68af9c0338"), "VIEW", "PREFERENCE.SENSITIVE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See religion, caste and other sensitive partner criteria.", true, false, true, true, "PREFERENCE", "View sensitive preferences", "SENSITIVE", null, null },
                    { new Guid("c021e321-094b-aa68-5df1-df939a2764ad"), "ARCHIVE", "PREFERENCE.ARCHIVE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Archive or restore a preference set.", true, false, true, true, "PREFERENCE", "Archive partner preferences", "PREFERENCE", null, null },
                    { new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), "UPDATE", "PREFERENCE.UPDATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change draft partner criteria of members in your scope.", true, false, false, true, "PREFERENCE", "Update partner preferences", "PREFERENCE", null, null },
                    { new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), "EDIT", "PREFERENCE.MATCHMAKER.EDIT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change negotiable criteria on behalf of a member.", true, false, false, true, "PREFERENCE", "Edit preferences for a member", "MATCHMAKER", null, null },
                    { new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), "VIEW", "PREFERENCE.MATCHMAKER.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See preferences of members you look after, including what may be relaxed.", true, false, false, true, "PREFERENCE", "View assigned preferences", "MATCHMAKER", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("04cda981-e796-99ce-efb9-2ffff85fd371"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("0544a89d-1471-2f32-7b8a-feeed3fd299f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("05eb4739-4de5-ae97-49d5-56166035d3e2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3b802290-19b8-3842-edb2-916256b380fd"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("1442788e-d6f0-0958-2a0b-7a7fc3514142"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("14c9546e-a29a-9628-7fd2-ac118ea6867e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("18f57270-77d5-bed9-dc1c-241e885f3ade"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("1a2940a6-6c86-b080-7383-e8813aafad52"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a963671d-1443-a49c-9791-5c68af9c0338"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("1ad7f145-ae2a-8e17-253d-4f59b0082119"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("1fb8c941-3f76-7b11-f141-e9e6ae2fd5a7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("2345605c-56e0-8df8-8912-209df2d61b71"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("24ac3b04-75ee-10f1-6e25-fdc8565081a4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a963671d-1443-a49c-9791-5c68af9c0338"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("28e0e176-72fb-17b2-574c-79412bdfc85c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("29d4cd93-4554-845e-3516-94faaf55762a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c021e321-094b-aa68-5df1-df939a2764ad"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("2a098f40-9660-8cad-0365-4875ea6dbb54"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("3bba18b1-9605-3f40-434c-ac29ac5ffb11"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("3bbf2f80-fff6-2595-b3f7-2079d0b2a279"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("97ed8824-c1f3-a3e6-90c4-efeca57022c5"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("448f4685-bb86-3eb4-70a1-a07b2133c348"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("03174ddb-bb7c-53d8-7afc-d356da77fa45"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("45688cf0-db63-3c94-f8cc-08b5c73b3dcd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("4869e48b-f412-ea7d-977e-0c9dab6029c7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("54d30aa6-c0a2-4e2c-8e1b-7105742c1bdd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a963671d-1443-a49c-9791-5c68af9c0338"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("5c65fd2d-a370-ebf5-13fc-60574f397bcf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3b802290-19b8-3842-edb2-916256b380fd"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("61ce1dbb-2b3e-d020-aaa3-518ab51b71f8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("632f6360-c9ae-e896-f39d-65c5254d3004"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c021e321-094b-aa68-5df1-df939a2764ad"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("63ed15b8-79e7-f082-9432-7b90f2e8c89f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("6428109e-19be-8f1b-8d6b-6f2fff2b41c0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("653fcc0c-b23b-4f62-447a-2ed8880a9a40"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("655ad44a-d110-0dc8-1e97-d01c3c7494c3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("65cb7ff2-0a8f-1c99-72dc-e240e5f89557"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("67e84e99-f90b-13c2-76d5-13603ec63bcf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3b802290-19b8-3842-edb2-916256b380fd"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("6a5b8a28-29cc-745d-3c2b-73ba14574d8c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5d69a78c-d0cb-b786-b043-af0283e1b195"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6a8afc29-b73a-d47e-bfee-b14076d06513"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3b802290-19b8-3842-edb2-916256b380fd"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6ac3a8b8-2c95-6b48-264f-553f13ff7dc1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("97ed8824-c1f3-a3e6-90c4-efeca57022c5"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6b6a4ce9-cc94-0c2e-c50b-c6da821fd6a4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6bb3f87e-c44e-b8e7-9d9b-77cd88ae0dea"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6d5facb8-b8d9-1e68-5745-d37a51bafdd6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("39983a1d-2f35-3fc9-b6aa-6ef17d6e6d23"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("713e438c-44b3-d7d2-de5d-e43a4a8f2769"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("39983a1d-2f35-3fc9-b6aa-6ef17d6e6d23"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("7210dbbc-b193-b9d6-0136-bcc65378806b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("7b87a331-aba6-03b5-a80d-f11577db8111"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("836c5c3d-95f0-bec3-db24-7d5776a3c828"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5d69a78c-d0cb-b786-b043-af0283e1b195"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("837f36d2-b17e-8582-aa5a-8fd44dc7b3be"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("18dd31f5-d681-70d1-5086-997dcc0fcf1a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("872c8370-a4f8-ec5f-e6a6-63df07cba999"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("8e06dc5b-2ee7-8f7e-68c1-d81dcb6adc2b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("085355b2-5b87-2f44-02ec-500b868d949e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("8fce2850-4a8c-8433-f1f2-5b35245c83d4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("a147f444-a6bd-538e-7a6d-b73688a0b352"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("a29a8abc-2100-d406-006f-d1819c91e11e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5d69a78c-d0cb-b786-b043-af0283e1b195"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a3c74311-0a82-cb5f-30fb-94ad5f452722"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a3edce50-2a03-dbc2-7cd7-8a929775164b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("a4f78773-6839-71f7-ffe5-71a8273c3232"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("abb07247-cb8a-301f-85b1-83051b04a0eb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("b2ad5b3e-c9f8-b9b0-d1cd-da0ef140b531"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("bf571cbb-ef47-2686-cac9-a911947ac81a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("c1d958a4-e09c-ee7b-c2d9-9b89331cee2e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("085355b2-5b87-2f44-02ec-500b868d949e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("c3cb8fdc-f75c-238a-6195-b99455c62b15"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("39983a1d-2f35-3fc9-b6aa-6ef17d6e6d23"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("c4be4137-b42d-2d29-8ff7-ff2c660e1c5d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("c5050b9c-9a6c-b03e-6d78-3a010699c5a0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("c61a7fa7-396d-a6dd-3942-01f5833f6a1e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3b802290-19b8-3842-edb2-916256b380fd"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("c68a20ed-ec81-d93e-bfd7-8d4dd6703077"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("c6d37d18-37a2-5fe9-b22b-ab7580fa468d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("085355b2-5b87-2f44-02ec-500b868d949e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("cbf1e89f-a32f-a161-9c4b-b7fa9d111b88"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("d42ffedb-5a70-b2c0-c6b0-b1b6db7e547a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("18dd31f5-d681-70d1-5086-997dcc0fcf1a"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("d529880a-add9-1585-7008-d754b24d1d6f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d62f5181-d109-a4ed-4f62-67907ddb766e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("da293d73-2e6e-8fe4-0e46-e5e16bfff271"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c021e321-094b-aa68-5df1-df939a2764ad"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("dfb1c98e-4f74-1b45-ff3a-b0ece999c0c4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("e0665440-493b-b3f0-a8a8-4951fcd89372"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("03174ddb-bb7c-53d8-7afc-d356da77fa45"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("e494df41-9116-6d01-e9f9-000c8be11051"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("ea3dbb6c-201b-02f8-7de1-1ddb62f93c4d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("ef07eba6-dddc-9145-b7ca-ec21a3662d1a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("624ce578-8e37-58d9-7642-6b41936138c1"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("f06b3dae-7972-bdae-1480-1c596e9ed084"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("f2ac22fc-c243-88d5-3fe8-9333b8516279"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("f571b8a2-a18f-b9ef-2e9a-3139b1b3fa59"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("64add158-5a0e-d488-a832-0b933dc66c56"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("fd23d44b-018f-d57e-b0d7-76fa36dec12e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("03174ddb-bb7c-53d8-7afc-d356da77fa45"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("085355b2-5b87-2f44-02ec-500b868d949e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("18dd31f5-d681-70d1-5086-997dcc0fcf1a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("39983a1d-2f35-3fc9-b6aa-6ef17d6e6d23"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3b802290-19b8-3842-edb2-916256b380fd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("40dd434f-2800-7ca7-b434-dd92aec25fc7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("48646656-d1ec-6dbc-3dba-04b67f88055a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5d69a78c-d0cb-b786-b043-af0283e1b195"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5ded6a18-17cc-7bc6-7e95-7504a5d2a8e4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("624ce578-8e37-58d9-7642-6b41936138c1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("64add158-5a0e-d488-a832-0b933dc66c56"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("97ed8824-c1f3-a3e6-90c4-efeca57022c5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a2e8182d-6f1a-28de-4232-a9654bd341d5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a963671d-1443-a49c-9791-5c68af9c0338"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("c021e321-094b-aa68-5df1-df939a2764ad"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("cd35fd5c-65e6-8de2-0528-61efa2cb941f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d5b06106-e02f-21b8-2635-1b9948a19104"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("de17daeb-ca29-bc53-e2b3-85dfdd8d6887"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("04cda981-e796-99ce-efb9-2ffff85fd371"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0544a89d-1471-2f32-7b8a-feeed3fd299f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("05eb4739-4de5-ae97-49d5-56166035d3e2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1442788e-d6f0-0958-2a0b-7a7fc3514142"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("14c9546e-a29a-9628-7fd2-ac118ea6867e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("18f57270-77d5-bed9-dc1c-241e885f3ade"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1a2940a6-6c86-b080-7383-e8813aafad52"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1ad7f145-ae2a-8e17-253d-4f59b0082119"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1fb8c941-3f76-7b11-f141-e9e6ae2fd5a7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2345605c-56e0-8df8-8912-209df2d61b71"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("24ac3b04-75ee-10f1-6e25-fdc8565081a4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("28e0e176-72fb-17b2-574c-79412bdfc85c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("29d4cd93-4554-845e-3516-94faaf55762a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2a098f40-9660-8cad-0365-4875ea6dbb54"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3bba18b1-9605-3f40-434c-ac29ac5ffb11"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3bbf2f80-fff6-2595-b3f7-2079d0b2a279"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("448f4685-bb86-3eb4-70a1-a07b2133c348"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("45688cf0-db63-3c94-f8cc-08b5c73b3dcd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4869e48b-f412-ea7d-977e-0c9dab6029c7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("54d30aa6-c0a2-4e2c-8e1b-7105742c1bdd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5c65fd2d-a370-ebf5-13fc-60574f397bcf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("61ce1dbb-2b3e-d020-aaa3-518ab51b71f8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("632f6360-c9ae-e896-f39d-65c5254d3004"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("63ed15b8-79e7-f082-9432-7b90f2e8c89f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6428109e-19be-8f1b-8d6b-6f2fff2b41c0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("653fcc0c-b23b-4f62-447a-2ed8880a9a40"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("655ad44a-d110-0dc8-1e97-d01c3c7494c3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("65cb7ff2-0a8f-1c99-72dc-e240e5f89557"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("67e84e99-f90b-13c2-76d5-13603ec63bcf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6a5b8a28-29cc-745d-3c2b-73ba14574d8c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6a8afc29-b73a-d47e-bfee-b14076d06513"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6ac3a8b8-2c95-6b48-264f-553f13ff7dc1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6b6a4ce9-cc94-0c2e-c50b-c6da821fd6a4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6bb3f87e-c44e-b8e7-9d9b-77cd88ae0dea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6d5facb8-b8d9-1e68-5745-d37a51bafdd6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("713e438c-44b3-d7d2-de5d-e43a4a8f2769"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7210dbbc-b193-b9d6-0136-bcc65378806b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7b87a331-aba6-03b5-a80d-f11577db8111"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("836c5c3d-95f0-bec3-db24-7d5776a3c828"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("837f36d2-b17e-8582-aa5a-8fd44dc7b3be"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("872c8370-a4f8-ec5f-e6a6-63df07cba999"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8e06dc5b-2ee7-8f7e-68c1-d81dcb6adc2b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8fce2850-4a8c-8433-f1f2-5b35245c83d4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a147f444-a6bd-538e-7a6d-b73688a0b352"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a29a8abc-2100-d406-006f-d1819c91e11e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a3c74311-0a82-cb5f-30fb-94ad5f452722"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a3edce50-2a03-dbc2-7cd7-8a929775164b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a4f78773-6839-71f7-ffe5-71a8273c3232"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("abb07247-cb8a-301f-85b1-83051b04a0eb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b2ad5b3e-c9f8-b9b0-d1cd-da0ef140b531"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bf571cbb-ef47-2686-cac9-a911947ac81a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c1d958a4-e09c-ee7b-c2d9-9b89331cee2e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c3cb8fdc-f75c-238a-6195-b99455c62b15"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c4be4137-b42d-2d29-8ff7-ff2c660e1c5d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c5050b9c-9a6c-b03e-6d78-3a010699c5a0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c61a7fa7-396d-a6dd-3942-01f5833f6a1e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c68a20ed-ec81-d93e-bfd7-8d4dd6703077"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c6d37d18-37a2-5fe9-b22b-ab7580fa468d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("cbf1e89f-a32f-a161-9c4b-b7fa9d111b88"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d42ffedb-5a70-b2c0-c6b0-b1b6db7e547a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d529880a-add9-1585-7008-d754b24d1d6f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d62f5181-d109-a4ed-4f62-67907ddb766e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("da293d73-2e6e-8fe4-0e46-e5e16bfff271"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dfb1c98e-4f74-1b45-ff3a-b0ece999c0c4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e0665440-493b-b3f0-a8a8-4951fcd89372"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e494df41-9116-6d01-e9f9-000c8be11051"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ea3dbb6c-201b-02f8-7de1-1ddb62f93c4d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ef07eba6-dddc-9145-b7ca-ec21a3662d1a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f06b3dae-7972-bdae-1480-1c596e9ed084"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f2ac22fc-c243-88d5-3fe8-9333b8516279"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f571b8a2-a18f-b9ef-2e9a-3139b1b3fa59"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fd23d44b-018f-d57e-b0d7-76fa36dec12e"));
        }
    }
}
