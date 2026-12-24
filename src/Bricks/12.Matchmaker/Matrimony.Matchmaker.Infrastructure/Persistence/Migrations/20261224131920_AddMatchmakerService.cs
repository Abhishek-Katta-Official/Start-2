using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchmakerService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "matchmaker");

            migrationBuilder.RenameTable(
                name: "MatchmakerStaff",
                schema: "crm",
                newName: "MatchmakerStaff",
                newSchema: "matchmaker");

            migrationBuilder.AddColumn<int>(
                name: "AssignmentRevision",
                schema: "matchmaker",
                table: "MatchmakerStaff",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CapacityLimit",
                schema: "matchmaker",
                table: "MatchmakerStaff",
                type: "int",
                nullable: false,
                defaultValue: 100);

            migrationBuilder.CreateTable(
                name: "MatchmakerActivities",
                schema: "matchmaker",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SourceEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_MatchmakerActivities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchmakerAssignments",
                schema: "matchmaker",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AssignedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EndedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EndedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EndReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChangeRequestedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ChangeRequestReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LastServedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_MatchmakerAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchmakerDelegations",
                schema: "matchmaker",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Actions = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GrantedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GrantedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    EndedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EndedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsWithdrawnByMember = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MatchmakerDelegations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchmakerOutboxMessages",
                schema: "matchmaker",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_MatchmakerOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchmakerProposals",
                schema: "matchmaker",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CandidateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchmakerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PresentedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AnsweredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AnsweredByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AnswerReasonCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AnswerNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_MatchmakerProposals", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000401"),
                columns: new[] { "AssignmentRevision", "CapacityLimit" },
                values: new object[] { 0, 100 });

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000402"),
                columns: new[] { "AssignmentRevision", "CapacityLimit" },
                values: new object[] { 0, 100 });

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000403"),
                columns: new[] { "AssignmentRevision", "CapacityLimit" },
                values: new object[] { 0, 100 });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerActivities_MemberUserId_OccurredOn",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                columns: new[] { "MemberUserId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerActivities_SourceEventId_MemberUserId",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                columns: new[] { "SourceEventId", "MemberUserId" },
                unique: true,
                filter: "[SourceEventId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerActivities_TargetUserId",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                column: "TargetUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerAssignments_ActiveMember",
                schema: "matchmaker",
                table: "MatchmakerAssignments",
                column: "MemberUserId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerAssignments_MatchmakerId_Status",
                schema: "matchmaker",
                table: "MatchmakerAssignments",
                columns: new[] { "MatchmakerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerAssignments_MatchmakerUserId_Status",
                schema: "matchmaker",
                table: "MatchmakerAssignments",
                columns: new[] { "MatchmakerUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerAssignments_MemberUserId_AssignedOn",
                schema: "matchmaker",
                table: "MatchmakerAssignments",
                columns: new[] { "MemberUserId", "AssignedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerAssignments_TenantId_BranchId_Status",
                schema: "matchmaker",
                table: "MatchmakerAssignments",
                columns: new[] { "TenantId", "BranchId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerDelegations_ActiveMember",
                schema: "matchmaker",
                table: "MatchmakerDelegations",
                column: "MemberUserId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerDelegations_MemberUserId_GrantedOn",
                schema: "matchmaker",
                table: "MatchmakerDelegations",
                columns: new[] { "MemberUserId", "GrantedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerDelegations_Status_ExpiresOn",
                schema: "matchmaker",
                table: "MatchmakerDelegations",
                columns: new[] { "Status", "ExpiresOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerOutboxMessages_PublishedOn_OccurredOn",
                schema: "matchmaker",
                table: "MatchmakerOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerProposals_CandidateUserId",
                schema: "matchmaker",
                table: "MatchmakerProposals",
                column: "CandidateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerProposals_MemberUserId_PresentedOn",
                schema: "matchmaker",
                table: "MatchmakerProposals",
                columns: new[] { "MemberUserId", "PresentedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerProposals_OpenCandidate",
                schema: "matchmaker",
                table: "MatchmakerProposals",
                columns: new[] { "MemberUserId", "CandidateUserId" },
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] = 'Presented'");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerProposals_Status_ExpiresOn",
                schema: "matchmaker",
                table: "MatchmakerProposals",
                columns: new[] { "Status", "ExpiresOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchmakerActivities",
                schema: "matchmaker");

            migrationBuilder.DropTable(
                name: "MatchmakerAssignments",
                schema: "matchmaker");

            migrationBuilder.DropTable(
                name: "MatchmakerDelegations",
                schema: "matchmaker");

            migrationBuilder.DropTable(
                name: "MatchmakerOutboxMessages",
                schema: "matchmaker");

            migrationBuilder.DropTable(
                name: "MatchmakerProposals",
                schema: "matchmaker");

            migrationBuilder.DropColumn(
                name: "AssignmentRevision",
                schema: "matchmaker",
                table: "MatchmakerStaff");

            migrationBuilder.DropColumn(
                name: "CapacityLimit",
                schema: "matchmaker",
                table: "MatchmakerStaff");

            migrationBuilder.EnsureSchema(
                name: "crm");

            migrationBuilder.RenameTable(
                name: "MatchmakerStaff",
                schema: "matchmaker",
                newName: "MatchmakerStaff",
                newSchema: "crm");
        }
    }
}
