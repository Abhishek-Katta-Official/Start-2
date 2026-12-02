using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMemberPermissions : Migration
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
                    { new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), "ACTIVATE", "MEMBER.ACTIVATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Activate pending or incomplete memberships.", true, false, false, true, "MEMBER", "Activate memberships", "MEMBER", null, null },
                    { new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), "REVOKE", "MEMBER.ACCESS.REVOKE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Revoke delegated access to a membership.", true, false, false, true, "MEMBER", "Revoke delegated access", "ACCESS", null, null },
                    { new Guid("1b79823e-d7b7-cd48-81ad-1e110f56fcc7"), "INACTIVATE", "MEMBER.INACTIVATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Mark a membership inactive.", true, false, false, true, "MEMBER", "Inactivate memberships", "MEMBER", null, null },
                    { new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), "MANAGE", "MEMBER.CONSENT.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Record consents captured at the branch.", true, false, false, true, "MEMBER", "Record consents", "CONSENT", null, null },
                    { new Guid("20bf4abd-29cb-61b1-c258-4ffe80902007"), "TRANSFER", "MEMBER.TENANT.TRANSFER", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Move a member to another bureau.", true, false, true, true, "MEMBER", "Transfer bureau membership", "TENANT", null, null },
                    { new Guid("2aa93474-4162-5817-ffca-cdf68d516e81"), "SUSPEND", "MEMBER.SUSPEND", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Suspend an active membership.", true, false, true, true, "MEMBER", "Suspend memberships", "MEMBER", null, null },
                    { new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), "CREATE", "MEMBER.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Register self, family-managed and bureau-assisted members.", true, false, false, true, "MEMBER", "Create memberships", "MEMBER", null, null },
                    { new Guid("4ccdce3e-df68-e0bd-3b41-64dda6199c8c"), "MERGE", "MEMBER.MERGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Merge a confirmed duplicate into the retained member.", true, false, true, true, "MEMBER", "Merge duplicate members", "MEMBER", null, null },
                    { new Guid("5eb14b98-b61c-660b-a2db-f01027086bb9"), "REVIEW", "MEMBER.DELETE.REVIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Approve, reject and complete closure and deletion requests.", true, false, true, true, "MEMBER", "Review closure and deletion", "DELETE", null, null },
                    { new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), "GRANT", "MEMBER.ACCESS.GRANT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Grant limited, expiring access to a membership.", true, false, false, true, "MEMBER", "Grant delegated access", "ACCESS", null, null },
                    { new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), "VIEW", "MEMBER.USER.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See who manages a membership.", true, false, false, true, "MEMBER", "View linked users", "USER", null, null },
                    { new Guid("799c3184-4c1a-254b-fb9f-46f6a40c9a18"), "TRANSFER", "MEMBER.BRANCH.TRANSFER", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Move a member to another branch of the bureau.", true, false, false, true, "MEMBER", "Transfer branch", "BRANCH", null, null },
                    { new Guid("87b97351-aea7-0e49-55c3-1721c2d42f21"), "MANAGE", "MEMBER.CONFIG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change member field settings and number sequences.", true, false, true, true, "MEMBER", "Configure member fields and numbers", "CONFIG", null, null },
                    { new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), "LINK", "MEMBER.USER.LINK", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Link a login to a membership.", true, false, false, true, "MEMBER", "Link users", "USER", null, null },
                    { new Guid("98ef346c-83cd-b8bf-6104-7ea316d8c26e"), "REVOKE", "MEMBER.USER.REVOKE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Remove a login's link to a membership.", true, false, true, true, "MEMBER", "Revoke user links", "USER", null, null },
                    { new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), "VIEW", "MEMBER.TENANT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See a member's bureaus and branch history.", true, false, false, true, "MEMBER", "View bureau associations", "TENANT", null, null },
                    { new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), "VIEW", "MEMBER.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See membership records, numbers and status.", true, false, false, true, "MEMBER", "View memberships", "MEMBER", null, null },
                    { new Guid("ac10a909-9afc-038a-f548-fe8f97d06a68"), "MANAGE", "MEMBER.TAG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create tags and tag members.", true, false, false, true, "MEMBER", "Manage member tags", "TAG", null, null },
                    { new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), "UPDATE", "MEMBER.UPDATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change permitted membership fields and relationships.", true, false, false, true, "MEMBER", "Update memberships", "MEMBER", null, null },
                    { new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), "REQUEST", "MEMBER.DELETE.REQUEST", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Open a closure, deletion or anonymisation request.", true, false, false, true, "MEMBER", "Request closure or deletion", "DELETE", null, null },
                    { new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), "VIEW", "MEMBER.HISTORY.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See status, branch and access history.", true, false, false, true, "MEMBER", "View membership history", "HISTORY", null, null },
                    { new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), "VIEW", "MEMBER.CONSENT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See a member's consent history.", true, false, false, true, "MEMBER", "View consents", "CONSENT", null, null },
                    { new Guid("e6b11223-ae85-7046-cf85-1b735952539a"), "REACTIVATE", "MEMBER.REACTIVATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Reactivate a suspended or inactive membership.", true, false, false, true, "MEMBER", "Reactivate memberships", "MEMBER", null, null },
                    { new Guid("e722fd8b-c7d2-1d3a-b1cc-7e3799f24ff1"), "CLOSE", "MEMBER.CLOSE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Approve closure of a membership.", true, false, true, true, "MEMBER", "Close memberships", "MEMBER", null, null },
                    { new Guid("e788e6df-f1d9-2b16-3fa0-e5450dd149a4"), "MANAGE", "MEMBER.SOURCE.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create and change registration sources.", true, false, false, true, "MEMBER", "Manage registration sources", "SOURCE", null, null },
                    { new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), "ASSIGN", "MEMBER.BRANCH.ASSIGN", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Assign a member to a branch.", true, false, false, true, "MEMBER", "Assign branch", "BRANCH", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("039f7849-b81c-7d97-9719-695838ae9734"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("0466b8a1-11e4-a121-e51f-36d2aeeb8081"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("0809633f-c1d2-d1f7-34d9-d0cb35699fdd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("0c31f4f7-1608-7624-9b74-c0b9dd282217"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("0d076da2-29e5-c3e0-48b7-957a2070b6f8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("10f35f84-7c74-0388-fe2e-4da4e515fbe5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("1197d770-cb00-81f2-f624-4a0987ef5a7d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("15e18e39-cfe2-b3c2-75a9-e8d4c081d5e8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("1b37491a-a703-e4d2-f870-ea592aa7515f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b79823e-d7b7-cd48-81ad-1e110f56fcc7"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("1d17e056-12ee-7c1c-97c3-e40414692f23"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("1d77676a-5368-4bc0-0886-a825c311d3eb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4ccdce3e-df68-e0bd-3b41-64dda6199c8c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("1de569cc-f005-5d6a-0ee9-0f498a1af5da"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("98ef346c-83cd-b8bf-6104-7ea316d8c26e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("1df575b4-fdbe-ec64-a155-6b7856c1017f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("1f35bb09-9cb7-fa1a-33de-006fbe2ef0d0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("27aee107-a03b-ffb6-ddae-924a8b7fbfd8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("27d12ecd-9230-84e0-da34-cda39d47770e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("28e30fce-1ca8-7eec-e2c0-ee0df871e5c4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("29041503-5e29-5534-83b4-de79ed18884b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5eb14b98-b61c-660b-a2db-f01027086bb9"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("293a7e89-fe80-0aac-3f57-ff117cc0bf47"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("2aaa6297-f7fc-2fb3-db94-dde1aa94ba80"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("2b6f686d-9b3d-35e8-8f7b-b7763217c6af"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("2c96f197-7694-e96a-4029-987ea9d8d658"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("87b97351-aea7-0e49-55c3-1721c2d42f21"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("2f98b7d1-618f-5639-f27d-4cc8e21bf20c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("32e44adf-b742-267a-6358-8edafbff316c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("799c3184-4c1a-254b-fb9f-46f6a40c9a18"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("33ee1c9e-c5c6-972b-5f54-eafcbc76402a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("20bf4abd-29cb-61b1-c258-4ffe80902007"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("35f09d07-43be-e241-d6a3-090d24da82ea"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("363554b9-2000-17c4-4372-d6aa45c116d5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("3afff95d-c17e-c554-39f2-224ba4d63d21"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("3be6a643-3325-eaab-d3c4-9491179e08d2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("3cdc456f-96aa-b586-f737-9e0a269776d8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("3dbec33e-cef6-c453-c3f0-dbc18faedb44"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("3e2b627e-6672-bf46-38cf-17f4268b6342"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("41cc2062-4390-57c3-782b-318bf654684f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("42f5d177-69a6-7c43-529d-83c7444447ae"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("43d6abde-066d-286b-d9d2-cf63f9b1cb06"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("468b7278-b238-7c64-a63a-765bfea8f68a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("4bec9eca-7f97-f35e-d177-a39975be9754"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("4e79a52e-f781-329a-c2e7-9f38b643dabb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("4ea0d64d-c58a-0175-f75a-ab579698f374"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("513b3405-f097-8005-6608-06f83ea70409"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("538c9ccd-e49f-3a5b-92d9-b96dcfe2d142"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5eb14b98-b61c-660b-a2db-f01027086bb9"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("554c0261-ffa2-3dbc-0241-d39f9b59a421"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("57b623d2-e8c0-fa20-b067-89045672f51f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("587047fa-5fac-0535-0bc3-777fd0450f4d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ac10a909-9afc-038a-f548-fe8f97d06a68"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("5a6f7e49-8f32-5b44-7545-aa03203bc4e4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("6152a326-7b5c-f65d-ad44-c5cb0fbb55c3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("668fa2b2-f342-69ed-14a7-f78642f7138a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e6b11223-ae85-7046-cf85-1b735952539a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("67c7752f-5135-93a6-6c79-d0e2bc3e697c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("2aa93474-4162-5817-ffca-cdf68d516e81"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("69219171-cdaa-73e4-1a9a-473bc6b0da38"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b79823e-d7b7-cd48-81ad-1e110f56fcc7"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6964904b-6c06-43ee-b88a-94457e464a12"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ac10a909-9afc-038a-f548-fe8f97d06a68"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("6b463c3f-c214-588b-c82c-c4618b21e6cc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6d637fb7-fc8e-799e-55e3-e46e0cc6d522"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("6f72e156-5610-41ad-45ea-ed29394b995b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("711f3254-5081-4dce-5817-ded7d8e281c7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("7449883d-8c03-8761-e221-9ed68e34efa0"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("74a9168c-a6d1-74a6-45c4-5e5799a47265"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("75b5b307-46bc-71e7-b99b-c85fff7d92ab"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("2aa93474-4162-5817-ffca-cdf68d516e81"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("76c8e95d-3f6e-dd42-9f65-8af5d868ebc9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("7ba4f266-a01b-6426-46f6-05165a56caa2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e6b11223-ae85-7046-cf85-1b735952539a"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("7be6132a-918a-223e-8e92-59ea2b21d58d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("7d2dd0d5-b59e-ed9c-8d57-2b403a708783"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("20bf4abd-29cb-61b1-c258-4ffe80902007"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("7d3f1e37-c424-4ea7-1378-313607a5b9ee"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("81df71c8-3a3d-ab3f-73db-de18a893d31e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("8632714b-c7ba-9409-2f37-9bc8c5e64934"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("88a1cdac-9b6e-05e8-17d2-f738cf65a66f"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("8944f081-5c17-cddc-d5eb-846b439bdaba"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("8defa6c4-1dba-1a10-de24-3087d788cd91"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ac10a909-9afc-038a-f548-fe8f97d06a68"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("960f07fe-d6b0-e7e7-3aee-bc1ffb994ccd"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("963056d1-933b-68d2-7cd8-bb95b2eae346"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("96b9f4e4-b957-dc96-1598-7380f61f7108"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("98ef346c-83cd-b8bf-6104-7ea316d8c26e"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("96bd4033-0fce-3003-bf47-47cf580a4744"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("97bdd1b5-9cf8-5089-681e-aec7a1c4bcea"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e6b11223-ae85-7046-cf85-1b735952539a"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("9b851651-47dc-2ca0-2dbe-a19413253e75"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e722fd8b-c7d2-1d3a-b1cc-7e3799f24ff1"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("9f4c472a-243c-825a-b092-9ae482efe2b9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e788e6df-f1d9-2b16-3fa0-e5450dd149a4"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("9f71f99d-7dbc-a139-fb5f-340ed1390421"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("a15e55a7-c591-9f33-6af2-c6c1c09c5688"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("799c3184-4c1a-254b-fb9f-46f6a40c9a18"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a251aef2-903b-13ea-754a-c014866052bc"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("a34cfb34-2c5d-3bfe-c74e-3ef34b22633a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e788e6df-f1d9-2b16-3fa0-e5450dd149a4"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a5a9e208-a8ae-157e-7c00-c8e29a28253c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e722fd8b-c7d2-1d3a-b1cc-7e3799f24ff1"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a6f7bae7-e0ca-7244-29d3-2579aaa848f9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("afc480d0-3de1-4ba9-828e-cc2920e15e50"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("b0d7dd5f-f6ba-f881-b8f5-fe27649863f2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("badf8c08-b2a3-2799-660f-283ea142be1b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("98ef346c-83cd-b8bf-6104-7ea316d8c26e"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("bd08c1b2-202d-8ee3-6e95-51ae5f220f63"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("c726723d-ac5f-6bc2-7250-b8eea0858895"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("e722fd8b-c7d2-1d3a-b1cc-7e3799f24ff1"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("c908821e-8b38-ccef-6056-33fc2752d42d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b79823e-d7b7-cd48-81ad-1e110f56fcc7"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("c97a651e-11b6-ab7e-0781-631517cbdd13"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("ca9fbccd-8813-43f7-d282-846079cc2ed8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("caeddead-cf97-51c6-b6ae-5314bb7ebb92"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("2aa93474-4162-5817-ffca-cdf68d516e81"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d12a0762-d2fb-500d-d5ff-f4419063dd39"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("d38b4765-1e3d-f694-7917-de722cfc38bb"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d53d70be-53f6-2dd3-e1c4-e0c58fd5e470"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("799c3184-4c1a-254b-fb9f-46f6a40c9a18"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("d58a66f0-962c-a3f2-6aba-23e67a914d22"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("d70b46a7-a2a1-acd4-3d91-69ccdf7a35ff"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d968dcb9-6077-dacc-2657-9f4dbc280965"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("dc7927f1-8be7-7c89-b701-e9c3b629fbed"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("5eb14b98-b61c-660b-a2db-f01027086bb9"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("dd29756c-a5e4-c165-9f54-860a641f0b40"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("dfae0716-a6d8-28fa-87d5-64489ffaae39"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), new Guid("2092c44f-cd44-baf7-4e85-030d11cd234e"), null, null },
                    { new Guid("e0d105fc-b40f-ccc6-c937-fb1ef594d7f7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("eb23bc88-17ae-a8ba-d382-6f193faf4105"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("ecbd97aa-c4d9-8cb7-1cf9-21ab912ff6e5"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("f2266f84-99c9-f782-2dc0-94b73d1ebd42"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("f4878066-cf0a-dd6c-913a-b6568aa01f3c"), null, null },
                    { new Guid("f38ba4d8-a870-3478-1f4d-a6ab732fe3ff"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), new Guid("9ab26169-71b1-381f-0f79-d6e4398f6fbe"), null, null },
                    { new Guid("fa17854d-e524-7d77-e854-096696709216"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null },
                    { new Guid("fe0fb054-326d-1fb6-f975-b8900ccd6643"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"), new Guid("0787070e-5f75-d514-1c34-90a7d58c6b2e"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("063e3efe-4f08-98dc-5def-b18a4771e8e4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0a71fb98-7cb8-ff24-3f7b-1bf394636fdc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1b79823e-d7b7-cd48-81ad-1e110f56fcc7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1b806299-dbee-73cf-666d-d81d915b4c35"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("20bf4abd-29cb-61b1-c258-4ffe80902007"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("2aa93474-4162-5817-ffca-cdf68d516e81"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3a09eeae-0437-264d-5c96-9fcc377d8917"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("4ccdce3e-df68-e0bd-3b41-64dda6199c8c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5eb14b98-b61c-660b-a2db-f01027086bb9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("62d08521-9b42-e3a3-40b6-a1bc93ee5a66"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("72d7b37f-7643-1b94-5070-79506cb3ad88"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("799c3184-4c1a-254b-fb9f-46f6a40c9a18"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("87b97351-aea7-0e49-55c3-1721c2d42f21"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("8d8f4ece-6d8f-949c-2e63-81184ff67347"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("98ef346c-83cd-b8bf-6104-7ea316d8c26e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a1deecf0-ea74-81e0-770b-5fe7ef8bae2c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a788cb23-8ab4-88ae-e049-2e4c4b44b819"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ac10a909-9afc-038a-f548-fe8f97d06a68"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("bf6e64cc-0d1b-490d-7f93-258e51bcd93c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("c3c5dc0c-82d8-43f0-c750-ce2c70d323fe"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("dd08fbc2-136f-fef9-1df9-257185b8f70b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("dfc7c2a5-5518-1af1-af42-893a1fbe450c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("e6b11223-ae85-7046-cf85-1b735952539a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("e722fd8b-c7d2-1d3a-b1cc-7e3799f24ff1"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("e788e6df-f1d9-2b16-3fa0-e5450dd149a4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("f178d2f9-5ffe-3583-c84f-6ebf14091fd5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("039f7849-b81c-7d97-9719-695838ae9734"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0466b8a1-11e4-a121-e51f-36d2aeeb8081"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0809633f-c1d2-d1f7-34d9-d0cb35699fdd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0c31f4f7-1608-7624-9b74-c0b9dd282217"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0d076da2-29e5-c3e0-48b7-957a2070b6f8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("10f35f84-7c74-0388-fe2e-4da4e515fbe5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1197d770-cb00-81f2-f624-4a0987ef5a7d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("15e18e39-cfe2-b3c2-75a9-e8d4c081d5e8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1b37491a-a703-e4d2-f870-ea592aa7515f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1d17e056-12ee-7c1c-97c3-e40414692f23"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1d77676a-5368-4bc0-0886-a825c311d3eb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1de569cc-f005-5d6a-0ee9-0f498a1af5da"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1df575b4-fdbe-ec64-a155-6b7856c1017f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1f35bb09-9cb7-fa1a-33de-006fbe2ef0d0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("27aee107-a03b-ffb6-ddae-924a8b7fbfd8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("27d12ecd-9230-84e0-da34-cda39d47770e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("28e30fce-1ca8-7eec-e2c0-ee0df871e5c4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("29041503-5e29-5534-83b4-de79ed18884b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("293a7e89-fe80-0aac-3f57-ff117cc0bf47"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2aaa6297-f7fc-2fb3-db94-dde1aa94ba80"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2b6f686d-9b3d-35e8-8f7b-b7763217c6af"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2c96f197-7694-e96a-4029-987ea9d8d658"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2f98b7d1-618f-5639-f27d-4cc8e21bf20c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("32e44adf-b742-267a-6358-8edafbff316c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("33ee1c9e-c5c6-972b-5f54-eafcbc76402a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("35f09d07-43be-e241-d6a3-090d24da82ea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("363554b9-2000-17c4-4372-d6aa45c116d5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3afff95d-c17e-c554-39f2-224ba4d63d21"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3be6a643-3325-eaab-d3c4-9491179e08d2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3cdc456f-96aa-b586-f737-9e0a269776d8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3dbec33e-cef6-c453-c3f0-dbc18faedb44"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3e2b627e-6672-bf46-38cf-17f4268b6342"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("41cc2062-4390-57c3-782b-318bf654684f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("42f5d177-69a6-7c43-529d-83c7444447ae"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("43d6abde-066d-286b-d9d2-cf63f9b1cb06"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("468b7278-b238-7c64-a63a-765bfea8f68a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4bec9eca-7f97-f35e-d177-a39975be9754"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4e79a52e-f781-329a-c2e7-9f38b643dabb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4ea0d64d-c58a-0175-f75a-ab579698f374"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("513b3405-f097-8005-6608-06f83ea70409"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("538c9ccd-e49f-3a5b-92d9-b96dcfe2d142"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("554c0261-ffa2-3dbc-0241-d39f9b59a421"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("57b623d2-e8c0-fa20-b067-89045672f51f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("587047fa-5fac-0535-0bc3-777fd0450f4d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("5a6f7e49-8f32-5b44-7545-aa03203bc4e4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6152a326-7b5c-f65d-ad44-c5cb0fbb55c3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("668fa2b2-f342-69ed-14a7-f78642f7138a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("67c7752f-5135-93a6-6c79-d0e2bc3e697c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("69219171-cdaa-73e4-1a9a-473bc6b0da38"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6964904b-6c06-43ee-b88a-94457e464a12"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6b463c3f-c214-588b-c82c-c4618b21e6cc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6d637fb7-fc8e-799e-55e3-e46e0cc6d522"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6f72e156-5610-41ad-45ea-ed29394b995b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("711f3254-5081-4dce-5817-ded7d8e281c7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7449883d-8c03-8761-e221-9ed68e34efa0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("74a9168c-a6d1-74a6-45c4-5e5799a47265"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("75b5b307-46bc-71e7-b99b-c85fff7d92ab"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("76c8e95d-3f6e-dd42-9f65-8af5d868ebc9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7ba4f266-a01b-6426-46f6-05165a56caa2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7be6132a-918a-223e-8e92-59ea2b21d58d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7d2dd0d5-b59e-ed9c-8d57-2b403a708783"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7d3f1e37-c424-4ea7-1378-313607a5b9ee"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("81df71c8-3a3d-ab3f-73db-de18a893d31e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8632714b-c7ba-9409-2f37-9bc8c5e64934"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("88a1cdac-9b6e-05e8-17d2-f738cf65a66f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8944f081-5c17-cddc-d5eb-846b439bdaba"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8defa6c4-1dba-1a10-de24-3087d788cd91"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("960f07fe-d6b0-e7e7-3aee-bc1ffb994ccd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("963056d1-933b-68d2-7cd8-bb95b2eae346"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("96b9f4e4-b957-dc96-1598-7380f61f7108"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("96bd4033-0fce-3003-bf47-47cf580a4744"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("97bdd1b5-9cf8-5089-681e-aec7a1c4bcea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9b851651-47dc-2ca0-2dbe-a19413253e75"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9f4c472a-243c-825a-b092-9ae482efe2b9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9f71f99d-7dbc-a139-fb5f-340ed1390421"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a15e55a7-c591-9f33-6af2-c6c1c09c5688"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a251aef2-903b-13ea-754a-c014866052bc"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a34cfb34-2c5d-3bfe-c74e-3ef34b22633a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a5a9e208-a8ae-157e-7c00-c8e29a28253c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a6f7bae7-e0ca-7244-29d3-2579aaa848f9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("afc480d0-3de1-4ba9-828e-cc2920e15e50"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b0d7dd5f-f6ba-f881-b8f5-fe27649863f2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("badf8c08-b2a3-2799-660f-283ea142be1b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("bd08c1b2-202d-8ee3-6e95-51ae5f220f63"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c726723d-ac5f-6bc2-7250-b8eea0858895"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c908821e-8b38-ccef-6056-33fc2752d42d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c97a651e-11b6-ab7e-0781-631517cbdd13"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ca9fbccd-8813-43f7-d282-846079cc2ed8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("caeddead-cf97-51c6-b6ae-5314bb7ebb92"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d12a0762-d2fb-500d-d5ff-f4419063dd39"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d38b4765-1e3d-f694-7917-de722cfc38bb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d53d70be-53f6-2dd3-e1c4-e0c58fd5e470"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d58a66f0-962c-a3f2-6aba-23e67a914d22"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d70b46a7-a2a1-acd4-3d91-69ccdf7a35ff"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d968dcb9-6077-dacc-2657-9f4dbc280965"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dc7927f1-8be7-7c89-b701-e9c3b629fbed"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dd29756c-a5e4-c165-9f54-860a641f0b40"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dfae0716-a6d8-28fa-87d5-64489ffaae39"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e0d105fc-b40f-ccc6-c937-fb1ef594d7f7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("eb23bc88-17ae-a8ba-d382-6f193faf4105"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ecbd97aa-c4d9-8cb7-1cf9-21ab912ff6e5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f2266f84-99c9-f782-2dc0-94b73d1ebd42"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f38ba4d8-a870-3478-1f4d-a6ab732fe3ff"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fa17854d-e524-7d77-e854-096696709216"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("fe0fb054-326d-1fb6-f975-b8900ccd6643"));
        }
    }
}
