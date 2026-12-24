using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchmakerPermissions : Migration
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
                    { new Guid("1ee14f53-2552-00b7-95e8-483802d808c2"), "MANAGE", "MATCHMAKER.ASSIGNMENT.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Give a member another matchmaker, with a reason.", true, false, true, true, "MATCHMAKER", "Change assignments", "ASSIGNMENT", null, null },
                    { new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"), "RECORD", "MATCHMAKER.DELEGATION.RECORD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Record what a member allowed in person or by phone. The member is told.", true, false, false, true, "MATCHMAKER", "Record a member's permission", "DELEGATION", null, null },
                    { new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"), "VIEW", "MATCHMAKER.WORKSPACE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See the members you look after, their permission and your proposals.", true, false, false, true, "MATCHMAKER", "Open the matchmaker desk", "WORKSPACE", null, null },
                    { new Guid("d0d5d648-d32a-14bb-be4a-a16fb43882cc"), "VIEW", "MATCHMAKER.ASSIGNMENT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See who looks after which member in your scope, and the workload.", true, false, false, true, "MATCHMAKER", "View assignments", "ASSIGNMENT", null, null },
                    { new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"), "CREATE", "MATCHMAKER.PROPOSAL.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Show a match to a member you look after.", true, false, false, true, "MATCHMAKER", "Propose matches", "PROPOSAL", null, null },
                    { new Guid("d637a6c7-bc6c-2151-0344-c7f7693ed3f3"), "MANAGE", "MATCHMAKER.CAPACITY.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change how many members a matchmaker can look after.", true, false, false, true, "MATCHMAKER", "Set caseload limits", "CAPACITY", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0865dd2d-7f8d-e769-0230-0793c2d1839f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("09d1cdf1-1a6a-5b10-9d9b-f044b49b904e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1ee14f53-2552-00b7-95e8-483802d808c2"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("28cd99a2-0423-016f-75e0-ed8ba1f1ffb8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("2c174dfb-9fe1-bd0e-3d63-d4d48d96d1cc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("2f5c5c8f-39dd-9d0c-b3e6-ac0f30075cc3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("38981ff8-3383-42ab-3bb6-e6994b564983"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d0d5d648-d32a-14bb-be4a-a16fb43882cc"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("3d064596-a040-939f-a668-2f5d14040e90"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("3f896a13-ab3c-ac7b-478b-a720a9c6ed38"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d0d5d648-d32a-14bb-be4a-a16fb43882cc"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("5cecf526-41b0-fdbd-ff44-14ee9dd5af98"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("65808e43-3b8d-4994-83b3-becbdf886cf5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1ee14f53-2552-00b7-95e8-483802d808c2"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("6657ef20-7eb6-aaa8-5cab-74324cea7f47"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6683b328-ca1e-655c-e541-8fc5fb8a87fa"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("6875ee55-56c5-da7e-651a-898b7277a111"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("79f65a88-5918-6ca2-cad2-1bfbbdb62415"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("87fd3984-5f10-8718-9792-7b59688b68f0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("8b281be8-6782-9718-93ec-357abf63030e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d0d5d648-d32a-14bb-be4a-a16fb43882cc"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a4983fdc-c748-3ba7-c6e3-79a6d8d8a52d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d637a6c7-bc6c-2151-0344-c7f7693ed3f3"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("bf5ce9cd-aa9d-4679-266c-9cc38d2ea4a7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d637a6c7-bc6c-2151-0344-c7f7693ed3f3"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("c6d1b81e-692d-5d10-5a3d-29ff1014c0f9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d637a6c7-bc6c-2151-0344-c7f7693ed3f3"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ef0d6b72-5adc-f92a-0b64-f48d3a4f493d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1ee14f53-2552-00b7-95e8-483802d808c2"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("fca23189-1446-50b9-403b-9f4d0e77379e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1ee14f53-2552-00b7-95e8-483802d808c2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("29340bae-7b27-2845-b3e4-a4f695b6f3de"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("82af1dc7-6a9f-056e-bbfa-9c4c88e85be5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d0d5d648-d32a-14bb-be4a-a16fb43882cc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d29ebd38-b3f0-a26a-fdec-4d1a81903ee6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d637a6c7-bc6c-2151-0344-c7f7693ed3f3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0865dd2d-7f8d-e769-0230-0793c2d1839f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("09d1cdf1-1a6a-5b10-9d9b-f044b49b904e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("28cd99a2-0423-016f-75e0-ed8ba1f1ffb8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2c174dfb-9fe1-bd0e-3d63-d4d48d96d1cc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2f5c5c8f-39dd-9d0c-b3e6-ac0f30075cc3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("38981ff8-3383-42ab-3bb6-e6994b564983"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3d064596-a040-939f-a668-2f5d14040e90"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3f896a13-ab3c-ac7b-478b-a720a9c6ed38"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5cecf526-41b0-fdbd-ff44-14ee9dd5af98"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("65808e43-3b8d-4994-83b3-becbdf886cf5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6657ef20-7eb6-aaa8-5cab-74324cea7f47"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6683b328-ca1e-655c-e541-8fc5fb8a87fa"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6875ee55-56c5-da7e-651a-898b7277a111"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("79f65a88-5918-6ca2-cad2-1bfbbdb62415"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("87fd3984-5f10-8718-9792-7b59688b68f0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8b281be8-6782-9718-93ec-357abf63030e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a4983fdc-c748-3ba7-c6e3-79a6d8d8a52d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bf5ce9cd-aa9d-4679-266c-9cc38d2ea4a7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c6d1b81e-692d-5d10-5a3d-29ff1014c0f9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ef0d6b72-5adc-f92a-0b64-f48d3a4f493d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fca23189-1446-50b9-403b-9f4d0e77379e"));
        }
    }
}
