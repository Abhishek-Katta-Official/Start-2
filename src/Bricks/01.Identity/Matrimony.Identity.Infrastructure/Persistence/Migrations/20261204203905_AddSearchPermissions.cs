using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchPermissions : Migration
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
                    { new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), "PREFERENCE", "SEARCH.PREFERENCE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Search with partner preferences.", true, false, false, true, "SEARCH", "Preference search", "SEARCH", null, null },
                    { new Guid("0630b802-1851-39ae-0617-907720d3061e"), "VIEW", "SEARCH.AUDIT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See sensitive filters in search history.", true, false, true, true, "SEARCH", "Audit searches", "AUDIT", null, null },
                    { new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), "ADVANCED", "SEARCH.ADVANCED", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Use advanced search filters.", true, false, false, true, "SEARCH", "Advanced search", "SEARCH", null, null },
                    { new Guid("067f352e-8ff7-143e-93a0-9e1999710ba2"), "PUBLISH", "SEARCH.CONFIG.PUBLISH", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Publish a new search filter configuration revision.", true, false, true, true, "SEARCH", "Publish search configuration", "CONFIG", null, null },
                    { new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), "MANAGE", "SEARCH.ALERT.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Pause and resume saved-search alerts.", true, false, false, true, "SEARCH", "Manage search alerts", "ALERT", null, null },
                    { new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), "EXECUTE", "SEARCH.TENANT.EXECUTE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Search all profiles in your bureau or branch scope.", true, false, false, true, "SEARCH", "Search the bureau", "TENANT", null, null },
                    { new Guid("3361b9c7-dc30-0091-c110-480c03d2e898"), "MANAGE", "SEARCH.CONFIG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Prepare search filter labels, availability, operators and limits.", true, false, true, true, "SEARCH", "Configure search filters", "CONFIG", null, null },
                    { new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), "EXECUTE", "SEARCH.MATCHMAKER.EXECUTE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Search candidates on behalf of members you look after.", true, false, false, true, "SEARCH", "Search for a member", "MATCHMAKER", null, null },
                    { new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), "DELETE", "SEARCH.SAVED.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Archive saved searches of members in your scope.", true, false, false, true, "SEARCH", "Archive saved searches", "SAVED", null, null },
                    { new Guid("6dda1cf8-8ce1-f0fc-7757-69ed1b00b88c"), "DELETE", "SEARCH.HISTORY.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Remove entries from a member's search history.", true, false, true, true, "SEARCH", "Delete search history", "HISTORY", null, null },
                    { new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), "VIEW_RESULTS", "SEARCH.VIEW_RESULTS", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See search result cards.", true, false, false, true, "SEARCH", "View search results", "SEARCH", null, null },
                    { new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), "VIEW", "SEARCH.HISTORY.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See the search history of members in your scope.", true, false, false, true, "SEARCH", "View search history", "HISTORY", null, null },
                    { new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), "CREATE", "SEARCH.SAVED.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Save a search for a member.", true, false, false, true, "SEARCH", "Save searches", "SAVED", null, null },
                    { new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"), "VIEW", "SEARCH.CONFIG.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See search filter configuration and index health.", true, false, false, true, "SEARCH", "View search settings", "CONFIG", null, null },
                    { new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), "UPDATE", "SEARCH.SAVED.UPDATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change saved searches of members in your scope.", true, false, false, true, "SEARCH", "Change saved searches", "SAVED", null, null },
                    { new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), "VIEW", "SEARCH.SAVED.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See saved searches of members in your scope.", true, false, false, true, "SEARCH", "View saved searches", "SAVED", null, null },
                    { new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), "BASIC", "SEARCH.BASIC", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Search published profiles with basic filters.", true, false, false, true, "SEARCH", "Basic search", "SEARCH", null, null },
                    { new Guid("f186ced1-7f9f-932a-c5d0-dba690d5e30e"), "REBUILD", "SEARCH.INDEX.REBUILD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Rebuild the candidate search index from profiles.", true, false, true, true, "SEARCH", "Rebuild the search index", "INDEX", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0167940a-94db-cff9-c156-fbce43a6d574"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("03beea65-4888-c3ad-fe7b-c6c352fd3fdf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("1155862d-71a8-89cc-95c3-245778a061ee"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("174af60f-f7be-5ead-dd8b-39e483d69d0f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("1850e5e8-44ff-5856-ab5d-2f6b541c2d96"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6dda1cf8-8ce1-f0fc-7757-69ed1b00b88c"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("18cca31d-b71c-e521-d0c5-dae10daaaa75"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("223aac68-dc0a-ca46-6d23-f311525d5ccc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("2bb2906e-9143-c780-94a3-cd9c5a5d9b50"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("2c2e4061-ddbb-cde5-8424-f3be1607eea2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("2d5d978c-52d1-73b0-9e59-77ccf6811f18"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("30790794-1438-5006-d49c-b410933ea9d2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("31f6e363-3d76-0ebd-2299-17b650f30984"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0630b802-1851-39ae-0617-907720d3061e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("33bd90b8-b4a5-1257-042c-c40ea9d2f661"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("3d3580f3-42bf-5b8d-4e8c-68c775bd0b45"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6dda1cf8-8ce1-f0fc-7757-69ed1b00b88c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("40bdd3ba-c77c-2760-24b5-d4e5514d7be7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("53f4e069-99cf-6421-f9b4-3d7650220c8f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("54fc7396-7665-18b6-e20c-61f20b707ad2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("583f0c4d-ae7c-a9a4-afb1-4282beef12e1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("5d18e922-438c-e18d-4ed3-0fbd21745f8c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("5e3675d4-27a6-af63-24cc-90b9c7d07498"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("64644e19-9506-8273-b486-5d01c168d32e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("649b3c7d-8822-e931-ede8-8e41f9fa937f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("668a6d06-52d9-b285-b2ac-38b120b79347"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("66ee5b60-e21c-f533-6a43-143539da630a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("68f817cd-58ca-2cad-6824-dddc27836f75"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("6bebd908-072a-af6e-02fe-a5664a1f72ad"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("6e06b6c1-a56a-58a3-5be7-bf53f605b4e6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6e3851ca-9823-e8ad-44b7-fd9de49e8a21"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("70c1faf7-22b0-fdd7-5179-96773ed4cd1a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("72f5409f-13a5-ad55-c76a-45bc47310567"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("73ed882a-512e-c7db-8383-e1951b372bef"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("772fd046-73f0-75aa-8292-9f3ca51a0c19"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("7e78fe34-9f31-0a29-ef90-3a42eeea92d6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("7f647ed1-e1cf-914c-2573-f727870b4aaf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("7ff39885-bdaa-453b-5b36-5d9ba902e884"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("802ebda5-831a-a5b6-036b-e007a0f6163e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3361b9c7-dc30-0091-c110-480c03d2e898"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("81c898ea-42ca-0bfc-d067-1590d033218c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("8285203b-d887-8aac-826e-8dd89837dfbf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("832ace67-08cd-1041-6b05-8b6e5fb7b601"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("8519f8c1-bcb7-bfd6-7411-bef210fbdaa6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("8612fdcc-3735-0f7f-3435-dd5bf6459def"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("8f8ac35c-218c-d4b9-588b-c67252afca92"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("8fc603b6-3f37-d04a-c650-5ab73611dccf"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("9283ed5a-5f51-bd86-634d-4821755c65b2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6dda1cf8-8ce1-f0fc-7757-69ed1b00b88c"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("941f5bef-b3c8-9708-4738-89af88704801"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("95ea6e30-2e42-ba3b-1d6a-4cf561fa7f35"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("9fae2f1d-f712-5d6d-34cc-0404d3a3e00e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f186ced1-7f9f-932a-c5d0-dba690d5e30e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a51caf32-c866-4bd3-8ec9-7f1b74909f36"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("a58246f4-883b-e0c6-cc07-96f01b0276ca"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0630b802-1851-39ae-0617-907720d3061e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("a8143a89-6982-dd5e-9a19-b5a62ae065ca"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("ab4be55b-f9a1-038c-9412-e01cdbbe6430"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("abef9b7d-cdb7-a235-af15-4916bc4ba9a7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ae4f5749-cf70-e9e7-e995-cdb1bf634ff5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0630b802-1851-39ae-0617-907720d3061e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("b2117236-925f-a8a5-bf17-49951dbb424a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("b5e6ef71-a9d4-2dd8-44a7-b71006ad2e2e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ba8cae42-174d-e78c-3c45-c187c322a72b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("bdac34b7-cbf4-eff4-02f9-d81464e42ec8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("be430900-5dc5-0a8a-dcbc-82cf892e0213"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("c102cbda-0a47-6dfd-365d-62669cc72b7e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("c8012420-3317-d19b-10af-916904f03ac0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("c8b7417c-0da8-13fb-1cc9-5a8fd7a3b4e7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("cd875bbd-e0c2-0e2c-151c-c55f89d6fddc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("067f352e-8ff7-143e-93a0-9e1999710ba2"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d123b376-bf54-25b0-8a94-276b2f90edee"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("d186230b-e0dc-99e3-182a-0cf8f0bee402"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("067f352e-8ff7-143e-93a0-9e1999710ba2"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("d3ebb696-c126-0212-4218-f74852e886a7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("d94e604c-d44c-61f6-700b-9a402b0e25a5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("e1a50ee3-61b5-61f3-da09-3801594500b8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3361b9c7-dc30-0091-c110-480c03d2e898"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("e50703a9-7349-ff50-461f-a155c3fac434"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("e50e709a-6111-7604-cccc-99245a8fb869"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("e62f094a-88eb-cd6e-cfe7-d37e1b6aa945"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("ed3c1004-eb9d-dc1b-d8b2-84968b0e6e82"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("f0fcf245-ff45-2452-b4ed-0f68d3f12250"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("f681c9d7-ecdb-69e2-5b0b-3c4be81f594c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("594ff052-2915-071c-9879-abfa6efd1f32"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("fcb9e57d-344e-f429-69bd-9a1f1f140ddb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ff37deba-0b7b-5573-e2e5-275c57efd1d1"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("039d6d35-e50e-a9a9-fc5d-f11978e7bd98"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0630b802-1851-39ae-0617-907720d3061e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0675db49-4626-df42-80dc-d1699bcfeb63"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("067f352e-8ff7-143e-93a0-9e1999710ba2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1a13cf5c-2393-550e-ef90-d4ab52be82be"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("212ca2a5-81ce-2896-3613-1ab4c2e5cf0e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3361b9c7-dc30-0091-c110-480c03d2e898"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("33e942b1-8e50-23b9-5900-c2c42c0f609f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("594ff052-2915-071c-9879-abfa6efd1f32"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("6dda1cf8-8ce1-f0fc-7757-69ed1b00b88c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("842b9c3d-b5aa-7939-1c9e-724cf4d2b0a3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("8d8b2fe9-3c39-2c7f-b949-f17f493f275e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("8fd2f079-76a4-0d78-8c1e-438143b57699"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9c2e3421-387a-3b57-fea0-351e269b20f6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a0412423-cf08-203e-9437-9fdb8d9dad01"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("afafab63-3be8-8795-b36e-8ebe16a5072e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d7ea4189-2ab1-1061-5c30-c4c7299d1456"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("f186ced1-7f9f-932a-c5d0-dba690d5e30e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0167940a-94db-cff9-c156-fbce43a6d574"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("03beea65-4888-c3ad-fe7b-c6c352fd3fdf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1155862d-71a8-89cc-95c3-245778a061ee"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("174af60f-f7be-5ead-dd8b-39e483d69d0f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1850e5e8-44ff-5856-ab5d-2f6b541c2d96"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("18cca31d-b71c-e521-d0c5-dae10daaaa75"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("223aac68-dc0a-ca46-6d23-f311525d5ccc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2bb2906e-9143-c780-94a3-cd9c5a5d9b50"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2c2e4061-ddbb-cde5-8424-f3be1607eea2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2d5d978c-52d1-73b0-9e59-77ccf6811f18"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("30790794-1438-5006-d49c-b410933ea9d2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("31f6e363-3d76-0ebd-2299-17b650f30984"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("33bd90b8-b4a5-1257-042c-c40ea9d2f661"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3d3580f3-42bf-5b8d-4e8c-68c775bd0b45"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("40bdd3ba-c77c-2760-24b5-d4e5514d7be7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("53f4e069-99cf-6421-f9b4-3d7650220c8f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("54fc7396-7665-18b6-e20c-61f20b707ad2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("583f0c4d-ae7c-a9a4-afb1-4282beef12e1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5d18e922-438c-e18d-4ed3-0fbd21745f8c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5e3675d4-27a6-af63-24cc-90b9c7d07498"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("64644e19-9506-8273-b486-5d01c168d32e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("649b3c7d-8822-e931-ede8-8e41f9fa937f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("668a6d06-52d9-b285-b2ac-38b120b79347"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("66ee5b60-e21c-f533-6a43-143539da630a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("68f817cd-58ca-2cad-6824-dddc27836f75"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6bebd908-072a-af6e-02fe-a5664a1f72ad"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6e06b6c1-a56a-58a3-5be7-bf53f605b4e6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6e3851ca-9823-e8ad-44b7-fd9de49e8a21"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("70c1faf7-22b0-fdd7-5179-96773ed4cd1a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("72f5409f-13a5-ad55-c76a-45bc47310567"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("73ed882a-512e-c7db-8383-e1951b372bef"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("772fd046-73f0-75aa-8292-9f3ca51a0c19"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7e78fe34-9f31-0a29-ef90-3a42eeea92d6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7f647ed1-e1cf-914c-2573-f727870b4aaf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7ff39885-bdaa-453b-5b36-5d9ba902e884"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("802ebda5-831a-a5b6-036b-e007a0f6163e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("81c898ea-42ca-0bfc-d067-1590d033218c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8285203b-d887-8aac-826e-8dd89837dfbf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("832ace67-08cd-1041-6b05-8b6e5fb7b601"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8519f8c1-bcb7-bfd6-7411-bef210fbdaa6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8612fdcc-3735-0f7f-3435-dd5bf6459def"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8f8ac35c-218c-d4b9-588b-c67252afca92"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8fc603b6-3f37-d04a-c650-5ab73611dccf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9283ed5a-5f51-bd86-634d-4821755c65b2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("941f5bef-b3c8-9708-4738-89af88704801"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("95ea6e30-2e42-ba3b-1d6a-4cf561fa7f35"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9fae2f1d-f712-5d6d-34cc-0404d3a3e00e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a51caf32-c866-4bd3-8ec9-7f1b74909f36"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a58246f4-883b-e0c6-cc07-96f01b0276ca"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a8143a89-6982-dd5e-9a19-b5a62ae065ca"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ab4be55b-f9a1-038c-9412-e01cdbbe6430"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("abef9b7d-cdb7-a235-af15-4916bc4ba9a7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ae4f5749-cf70-e9e7-e995-cdb1bf634ff5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b2117236-925f-a8a5-bf17-49951dbb424a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b5e6ef71-a9d4-2dd8-44a7-b71006ad2e2e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ba8cae42-174d-e78c-3c45-c187c322a72b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bdac34b7-cbf4-eff4-02f9-d81464e42ec8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("be430900-5dc5-0a8a-dcbc-82cf892e0213"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c102cbda-0a47-6dfd-365d-62669cc72b7e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c8012420-3317-d19b-10af-916904f03ac0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c8b7417c-0da8-13fb-1cc9-5a8fd7a3b4e7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("cd875bbd-e0c2-0e2c-151c-c55f89d6fddc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d123b376-bf54-25b0-8a94-276b2f90edee"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d186230b-e0dc-99e3-182a-0cf8f0bee402"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d3ebb696-c126-0212-4218-f74852e886a7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d94e604c-d44c-61f6-700b-9a402b0e25a5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e1a50ee3-61b5-61f3-da09-3801594500b8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e50703a9-7349-ff50-461f-a155c3fac434"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e50e709a-6111-7604-cccc-99245a8fb869"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e62f094a-88eb-cd6e-cfe7-d37e1b6aa945"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ed3c1004-eb9d-dc1b-d8b2-84968b0e6e82"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f0fcf245-ff45-2452-b4ed-0f68d3f12250"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f681c9d7-ecdb-69e2-5b0b-3c4be81f594c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fcb9e57d-344e-f429-69bd-9a1f1f140ddb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ff37deba-0b7b-5573-e2e5-275c57efd1d1"));
        }
    }
}
