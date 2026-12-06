using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Tenant.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantLifecycleAndProvisioning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "tenant",
                table: "BureauTenants",
                newName: "DisplayName");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ActivatedOn",
                schema: "tenant",
                table: "BureauTenants",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosedOn",
                schema: "tenant",
                table: "BureauTenants",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosureRequestedOn",
                schema: "tenant",
                table: "BureauTenants",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultCulture",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultCurrency",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultTimeZone",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LegalName",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryContactEmail",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryContactName",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryContactPhone",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationReference",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuspendedOn",
                schema: "tenant",
                table: "BureauTenants",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenantType",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
UPDATE [tenant].[BureauTenants]
SET [LegalName] = CASE WHEN [LegalName] = N'' THEN [DisplayName] ELSE [LegalName] END,
    [TenantType] = CASE WHEN [TenantType] = N'' THEN N'Bureau' ELSE [TenantType] END,
    [CountryCode] = CASE WHEN [CountryCode] = N'' THEN N'IN' ELSE [CountryCode] END,
    [DefaultCurrency] = CASE WHEN [DefaultCurrency] = N'' THEN N'INR' ELSE [DefaultCurrency] END,
    [DefaultTimeZone] = CASE WHEN [DefaultTimeZone] = N'' THEN N'Asia/Kolkata' ELSE [DefaultTimeZone] END,
    [DefaultCulture] = CASE WHEN [DefaultCulture] = N'' THEN N'en-IN' ELSE [DefaultCulture] END,
    [Status] = CASE [Status] WHEN N'Pending' THEN N'Provisioning' WHEN N'Archived' THEN N'Closed' ELSE [Status] END,
    [ActivatedOn] = CASE WHEN [Status] = N'Active' AND [ActivatedOn] IS NULL THEN [CreatedOn] ELSE [ActivatedOn] END,
    [ClosedOn] = CASE WHEN [Status] = N'Archived' AND [ClosedOn] IS NULL THEN COALESCE([UpdatedOn], [CreatedOn]) ELSE [ClosedOn] END;");

            migrationBuilder.CreateTable(
                name: "TenantAuditEntries",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChangeSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantAuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantInvitations",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    RoleCode = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    InvitedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AcceptedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AcceptedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SentCount = table.Column<int>(type: "int", nullable: false),
                    LastSentOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantInvitations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantOutboxMessages",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    LastError = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantProvisioningJobs",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CurrentStep = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    LastErrorCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OwnerEmail = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    DefaultBranchName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    OwnerInvitationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DefaultBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CompletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantProvisioningJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantStatusHistory",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    ToStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantStatusHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantUsers",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    RoleAssignmentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JoinedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastAccessOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantUsers", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "tenant",
                table: "BureauTenants",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000200"),
                columns: new[] { "ActivatedOn", "ClosedOn", "ClosureRequestedOn", "CountryCode", "DefaultCulture", "DefaultCurrency", "DefaultTimeZone", "LegalName", "PrimaryContactEmail", "PrimaryContactName", "PrimaryContactPhone", "RegistrationReference", "SuspendedOn", "TenantType" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "IN", "en-IN", "INR", "Asia/Kolkata", "Sri Lakshmi Marriage Bureau", null, null, null, null, null, "Bureau" });

            migrationBuilder.CreateIndex(
                name: "IX_BureauTenants_Code",
                schema: "tenant",
                table: "BureauTenants",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TenantAuditEntries_TenantId",
                schema: "tenant",
                table: "TenantAuditEntries",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantAuditEntries_TenantId_OccurredOn",
                schema: "tenant",
                table: "TenantAuditEntries",
                columns: new[] { "TenantId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantInvitations_TenantId",
                schema: "tenant",
                table: "TenantInvitations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantInvitations_TokenHash",
                schema: "tenant",
                table: "TenantInvitations",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TenantOutboxMessages_PublishedOn_OccurredOn",
                schema: "tenant",
                table: "TenantOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantProvisioningJobs_IdempotencyKey",
                schema: "tenant",
                table: "TenantProvisioningJobs",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TenantProvisioningJobs_TenantId",
                schema: "tenant",
                table: "TenantProvisioningJobs",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantStatusHistory_TenantId",
                schema: "tenant",
                table: "TenantStatusHistory",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantStatusHistory_TenantId_ChangedOn",
                schema: "tenant",
                table: "TenantStatusHistory",
                columns: new[] { "TenantId", "ChangedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantUsers_TenantId",
                schema: "tenant",
                table: "TenantUsers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantUsers_TenantId_UserId",
                schema: "tenant",
                table: "TenantUsers",
                columns: new[] { "TenantId", "UserId" },
                unique: true,
                filter: "[Status] IN ('Invited', 'Active') AND [IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TenantAuditEntries",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "TenantInvitations",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "TenantOutboxMessages",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "TenantProvisioningJobs",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "TenantStatusHistory",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "TenantUsers",
                schema: "tenant");

            migrationBuilder.DropIndex(
                name: "IX_BureauTenants_Code",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "ActivatedOn",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "ClosureRequestedOn",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "DefaultCulture",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "DefaultCurrency",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "DefaultTimeZone",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "LegalName",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "PrimaryContactEmail",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "PrimaryContactName",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "PrimaryContactPhone",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "RegistrationReference",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "SuspendedOn",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "TenantType",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                schema: "tenant",
                table: "BureauTenants",
                newName: "Name");
        }
    }
}
