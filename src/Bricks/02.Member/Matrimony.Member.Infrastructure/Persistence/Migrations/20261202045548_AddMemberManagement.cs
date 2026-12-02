using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Member.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMemberManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_Status",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ActivatedOn",
                schema: "member",
                table: "MemberAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosedOn",
                schema: "member",
                table: "MemberAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureReasonCode",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureRemarks",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTestRecord",
                schema: "member",
                table: "MemberAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MemberNumber",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MemberType",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "MergedIntoMemberId",
                schema: "member",
                table: "MemberAccounts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                schema: "member",
                table: "MemberAccounts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RegisteredOn",
                schema: "member",
                table: "MemberAccounts",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SuspendedOn",
                schema: "member",
                table: "MemberAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MemberAccessGrants",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdentityUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessScope = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GrantedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RevokedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    GrantedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RevokedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_MemberAccessGrants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberConsents",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsentType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ConsentVersion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false),
                    CapturedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    WithdrawnOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CapturedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaptureChannel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EvidenceReference = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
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
                    table.PrimaryKey("PK_MemberConsents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberDeletionRequests",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RequestedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ReviewedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CompletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    StatusBeforeRequest = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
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
                    table.PrimaryKey("PK_MemberDeletionRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberFieldSettings",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PropertyName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    Visible = table.Column<bool>(type: "bit", nullable: true),
                    Editable = table.Column<bool>(type: "bit", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_MemberFieldSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberMergeHistory",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MergeReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MergedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    MergedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MergeReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReversalReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MergePlan = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_MemberMergeHistory", x => x.Id);
                    table.CheckConstraint("CK_MemberMergeHistory_Different", "[SourceMemberId] <> [TargetMemberId]");
                });

            migrationBuilder.CreateTable(
                name: "MemberNumberSequences",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Prefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CurrentValue = table.Column<long>(type: "bigint", nullable: false),
                    NumberLength = table.Column<int>(type: "int", nullable: false),
                    ResetPeriod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastResetOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MemberNumberSequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberOutboxMessages",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_MemberOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberRelationships",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelatedMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationshipType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_MemberRelationships", x => x.Id);
                    table.CheckConstraint("CK_MemberRelationships_NotSelf", "[MemberId] <> [RelatedMemberId]");
                });

            migrationBuilder.CreateTable(
                name: "MemberSources",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MemberSources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberStatusHistory",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CorrelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_MemberStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberStatusHistory_MemberAccounts_MemberId",
                        column: x => x.MemberId,
                        principalSchema: "member",
                        principalTable: "MemberAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberTags",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MemberTags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberTenants",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MembershipStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    JoinedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LeftOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ExternalMemberReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_MemberTenants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberUsers",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdentityUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelationshipType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CanManageMembership = table.Column<bool>(type: "bit", nullable: false),
                    CanEditProfile = table.Column<bool>(type: "bit", nullable: false),
                    CanReceiveNotifications = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LinkedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RevokedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RevokedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RevocationReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LinkReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InvitationCodeHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    InvitationSentOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_MemberUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemberRegistrations",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberSourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistrationKind = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RegistrationChannel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RegisteredByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegistrationReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferralMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisteredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RegistrationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RegistrationMetadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_MemberRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberRegistrations_MemberSources_MemberSourceId",
                        column: x => x.MemberSourceId,
                        principalSchema: "member",
                        principalTable: "MemberSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberTagAssignments",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberTagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RemovedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RemovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_MemberTagAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberTagAssignments_MemberTags_MemberTagId",
                        column: x => x.MemberTagId,
                        principalSchema: "member",
                        principalTable: "MemberTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberBranchHistory",
                schema: "member",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UnassignedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AssignmentReason = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AssignedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_MemberBranchHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberBranchHistory_MemberTenants_MemberTenantId",
                        column: x => x.MemberTenantId,
                        principalSchema: "member",
                        principalTable: "MemberTenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "member",
                table: "MemberNumberSequences",
                columns: new[] { "Id", "BranchId", "CreatedBy", "CreatedOn", "CurrentValue", "DeletedBy", "DeletedOn", "IsActive", "IsDeleted", "LastResetOn", "NumberLength", "Prefix", "ResetPeriod", "TenantId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000002000"), null, "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0L, null, null, true, false, null, 6, "MBR", "Never", null, null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002001"), new Guid("0193a000-0000-7000-8000-000000000301"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0L, null, null, true, false, null, 6, "HYD-MBR", "Never", new Guid("0193a000-0000-7000-8000-000000000200"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002002"), new Guid("0193a000-0000-7000-8000-000000000302"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0L, null, null, true, false, null, 6, "KRM-MBR", "Never", new Guid("0193a000-0000-7000-8000-000000000200"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002003"), new Guid("0193a000-0000-7000-8000-000000000303"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0L, null, null, true, false, null, 6, "BLR-MBR", "Never", new Guid("0193a000-0000-7000-8000-000000000200"), null, null }
                });

            migrationBuilder.InsertData(
                schema: "member",
                table: "MemberSources",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "Description", "DisplayOrder", "IsActive", "IsDeleted", "IsSystemDefined", "Name", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000002101"), "WEBSITE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 1, true, false, true, "Website", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002102"), "MOBILE_APP", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 2, true, false, true, "Mobile app", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002103"), "WALK_IN", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 3, true, false, true, "Walk-in", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002104"), "REFERRAL", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 4, true, false, true, "Referral", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002105"), "SOCIAL_MEDIA", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 5, true, false, true, "Social media", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002106"), "ADVERTISEMENT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 6, true, false, true, "Advertisement", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002107"), "PHONE_ENQUIRY", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 7, true, false, true, "Phone enquiry", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002108"), "IMPORTED", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 8, true, false, true, "Imported", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002109"), "PARTNER_BUREAU", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, 9, true, false, true, "Partner bureau", null, null }
                });

            migrationBuilder.InsertData(
                schema: "member",
                table: "MemberTags",
                columns: new[] { "Id", "Category", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "Description", "IsActive", "IsDeleted", "IsSystemDefined", "Name", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000002201"), "Business", "VIP_CUSTOMER", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, true, false, true, "VIP customer", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002202"), "Service", "CONCIERGE_SERVICE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, true, false, true, "Concierge service", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002203"), "Acquisition", "WALK_IN_CUSTOMER", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, true, false, true, "Walk-in customer", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002204"), "Acquisition", "REFERRAL_CUSTOMER", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, true, false, true, "Referral customer", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000002205"), "Service", "HIGH_PRIORITY_SERVICE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, true, false, true, "High-priority service", null, null }
                });

            migrationBuilder.Sql("""
                WITH numbered AS (
                    SELECT [Id], ROW_NUMBER() OVER (ORDER BY [CreatedOn], [Id]) AS [RowNumber] FROM [member].[MemberAccounts]
                )
                UPDATE account SET
                    [MemberNumber] = CONCAT('MBR-', RIGHT(REPLICATE('0', 6) + CAST(numbered.[RowNumber] AS varchar(12)), 6)),
                    [PublicId] = NEWID(),
                    [RegisteredOn] = account.[CreatedOn],
                    [ActivatedOn] = CASE WHEN account.[Status] IN ('Active', 'Paused') THEN account.[CreatedOn] ELSE NULL END,
                    [MemberType] = CASE account.[ProfileFor] WHEN 'Myself' THEN 'Individual' WHEN 'Client' THEN 'BureauCreated' ELSE 'FamilyManaged' END,
                    [ClosedOn] = CASE WHEN account.[Status] IN ('Married', 'Deactivated') THEN COALESCE(account.[UpdatedOn], account.[CreatedOn]) ELSE NULL END,
                    [ClosureReasonCode] = CASE account.[Status] WHEN 'Married' THEN 'MARRIED' WHEN 'Deactivated' THEN 'DEACTIVATED' ELSE NULL END,
                    [Status] = CASE account.[Status] WHEN 'Paused' THEN 'Inactive' WHEN 'Married' THEN 'Closed' WHEN 'Deactivated' THEN 'Closed' ELSE account.[Status] END
                FROM [member].[MemberAccounts] AS account
                INNER JOIN numbered ON numbered.[Id] = account.[Id];

                UPDATE [member].[MemberNumberSequences]
                SET [CurrentValue] = (SELECT COUNT(*) FROM [member].[MemberAccounts])
                WHERE [Id] = '0193a000-0000-7000-8000-000000002000';

                INSERT INTO [member].[MemberUsers] ([Id], [MemberId], [IdentityUserId], [RelationshipType], [IsPrimary], [CanManageMembership], [CanEditProfile], [CanReceiveNotifications], [Status], [LinkedOn], [LinkReason], [CreatedOn], [CreatedBy], [IsDeleted])
                SELECT NEWID(), [Id], [UserId],
                    CASE [ProfileFor] WHEN 'Myself' THEN 'Self' WHEN 'Client' THEN 'Self' WHEN 'Son' THEN 'Parent' WHEN 'Daughter' THEN 'Parent' ELSE 'Other' END,
                    1, 1, 1, 1, 'Active', [CreatedOn], 'Backfilled from the existing member account', SYSDATETIMEOFFSET(), 'migration', 0
                FROM [member].[MemberAccounts];

                INSERT INTO [member].[MemberRegistrations] ([Id], [MemberId], [MemberSourceId], [RegistrationKind], [RegistrationChannel], [RegisteredOn], [RegistrationStatus], [CreatedOn], [CreatedBy], [IsDeleted])
                SELECT NEWID(), [Id],
                    CASE WHEN [ProfileFor] = 'Client' THEN '0193a000-0000-7000-8000-000000002103' ELSE '0193a000-0000-7000-8000-000000002101' END,
                    CASE [ProfileFor] WHEN 'Myself' THEN 'Self' WHEN 'Client' THEN 'BureauAssisted' ELSE 'FamilyManaged' END,
                    CASE WHEN [ProfileFor] = 'Client' THEN 'Branch' ELSE 'Web' END,
                    [CreatedOn], 'Completed', SYSDATETIMEOFFSET(), 'migration', 0
                FROM [member].[MemberAccounts];

                INSERT INTO [member].[MemberStatusHistory] ([Id], [MemberId], [PreviousStatus], [NewStatus], [ReasonCode], [Remarks], [ChangedOn], [CreatedOn], [CreatedBy], [IsDeleted])
                SELECT NEWID(), [Id], NULL, [Status], 'MIGRATED', 'Status when Member Management was introduced', SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET(), 'migration', 0
                FROM [member].[MemberAccounts];

                INSERT INTO [member].[MemberTenants] ([Id], [MemberId], [TenantId], [MembershipStatus], [IsPrimary], [JoinedOn], [CreatedOn], [CreatedBy], [IsDeleted])
                SELECT NEWID(), [Id], '0193a000-0000-7000-8000-000000000200', 'Active', 1, COALESCE([UpdatedOn], [CreatedOn]), SYSDATETIMEOFFSET(), 'migration', 0
                FROM [member].[MemberAccounts]
                WHERE [Status] <> 'Closed' AND ([BranchId] IN ('0193a000-0000-7000-8000-000000000301', '0193a000-0000-7000-8000-000000000302', '0193a000-0000-7000-8000-000000000303') OR [ProfileFor] = 'Client');

                INSERT INTO [member].[MemberBranchHistory] ([Id], [MemberTenantId], [MemberId], [BranchId], [AssignedOn], [AssignmentReason], [Remarks], [AssignedByUserId], [CreatedOn], [CreatedBy], [IsDeleted])
                SELECT NEWID(), membership.[Id], account.[Id], account.[BranchId], membership.[JoinedOn], 'Initial', 'Backfilled from the existing branch choice', '00000000-0000-0000-0000-000000000000', SYSDATETIMEOFFSET(), 'migration', 0
                FROM [member].[MemberAccounts] AS account
                INNER JOIN [member].[MemberTenants] AS membership ON membership.[MemberId] = account.[Id]
                WHERE account.[BranchId] IN ('0193a000-0000-7000-8000-000000000301', '0193a000-0000-7000-8000-000000000302', '0193a000-0000-7000-8000-000000000303');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_MemberNumber",
                schema: "member",
                table: "MemberAccounts",
                column: "MemberNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_MergedIntoMemberId",
                schema: "member",
                table: "MemberAccounts",
                column: "MergedIntoMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_PublicId",
                schema: "member",
                table: "MemberAccounts",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_Status_MemberType_RegisteredOn",
                schema: "member",
                table: "MemberAccounts",
                columns: new[] { "Status", "MemberType", "RegisteredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccessGrants_IdentityUserId",
                schema: "member",
                table: "MemberAccessGrants",
                column: "IdentityUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccessGrants_MemberId_IdentityUserId",
                schema: "member",
                table: "MemberAccessGrants",
                columns: new[] { "MemberId", "IdentityUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberBranchHistory_MemberId_BranchId",
                schema: "member",
                table: "MemberBranchHistory",
                columns: new[] { "MemberId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberBranchHistory_MemberTenantId_UnassignedOn",
                schema: "member",
                table: "MemberBranchHistory",
                columns: new[] { "MemberTenantId", "UnassignedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberConsents_MemberId_ConsentType_CapturedOn",
                schema: "member",
                table: "MemberConsents",
                columns: new[] { "MemberId", "ConsentType", "CapturedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberDeletionRequests_OpenRequest",
                schema: "member",
                table: "MemberDeletionRequests",
                column: "MemberId",
                unique: true,
                filter: "[Status] IN ('Requested', 'UnderReview', 'Approved') AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberDeletionRequests_Status",
                schema: "member",
                table: "MemberDeletionRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFieldSettings_Scope_ScopeId_PropertyName",
                schema: "member",
                table: "MemberFieldSettings",
                columns: new[] { "Scope", "ScopeId", "PropertyName" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberMergeHistory_SourceMemberId",
                schema: "member",
                table: "MemberMergeHistory",
                column: "SourceMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberMergeHistory_TargetMemberId",
                schema: "member",
                table: "MemberMergeHistory",
                column: "TargetMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberNumberSequences_TenantId_BranchId_IsActive",
                schema: "member",
                table: "MemberNumberSequences",
                columns: new[] { "TenantId", "BranchId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberOutboxMessages_PublishedOn_OccurredOn",
                schema: "member",
                table: "MemberOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRegistrations_MemberId",
                schema: "member",
                table: "MemberRegistrations",
                column: "MemberId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRegistrations_MemberSourceId",
                schema: "member",
                table: "MemberRegistrations",
                column: "MemberSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRegistrations_RegisteredByUserId_IdempotencyKey",
                schema: "member",
                table: "MemberRegistrations",
                columns: new[] { "RegisteredByUserId", "IdempotencyKey" },
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRelationships_MemberId_RelatedMemberId",
                schema: "member",
                table: "MemberRelationships",
                columns: new[] { "MemberId", "RelatedMemberId" },
                unique: true,
                filter: "[Status] IN ('Pending', 'Confirmed') AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberRelationships_RelatedMemberId",
                schema: "member",
                table: "MemberRelationships",
                column: "RelatedMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberSources_Code",
                schema: "member",
                table: "MemberSources",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberStatusHistory_MemberId_ChangedOn",
                schema: "member",
                table: "MemberStatusHistory",
                columns: new[] { "MemberId", "ChangedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberTagAssignments_MemberId_MemberTagId",
                schema: "member",
                table: "MemberTagAssignments",
                columns: new[] { "MemberId", "MemberTagId" },
                unique: true,
                filter: "[RemovedOn] IS NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberTagAssignments_MemberTagId",
                schema: "member",
                table: "MemberTagAssignments",
                column: "MemberTagId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberTags_Code",
                schema: "member",
                table: "MemberTags",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberTenants_MemberId_MembershipStatus",
                schema: "member",
                table: "MemberTenants",
                columns: new[] { "MemberId", "MembershipStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberTenants_TenantId",
                schema: "member",
                table: "MemberTenants",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberTenants_TenantId_ExternalMemberReference",
                schema: "member",
                table: "MemberTenants",
                columns: new[] { "TenantId", "ExternalMemberReference" },
                unique: true,
                filter: "[ExternalMemberReference] IS NOT NULL AND [MembershipStatus] = 'Active' AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberTenants_TenantId_MembershipStatus",
                schema: "member",
                table: "MemberTenants",
                columns: new[] { "TenantId", "MembershipStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberUsers_IdentityUserId_Status",
                schema: "member",
                table: "MemberUsers",
                columns: new[] { "IdentityUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberUsers_InvitationCodeHash",
                schema: "member",
                table: "MemberUsers",
                column: "InvitationCodeHash",
                filter: "[InvitationCodeHash] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MemberUsers_MemberId_IdentityUserId",
                schema: "member",
                table: "MemberUsers",
                columns: new[] { "MemberId", "IdentityUserId" },
                unique: true,
                filter: "[Status] <> 'Revoked' AND [IdentityUserId] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MemberUsers_MemberId_IsPrimary_Status",
                schema: "member",
                table: "MemberUsers",
                columns: new[] { "MemberId", "IsPrimary", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberAccessGrants",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberBranchHistory",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberConsents",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberDeletionRequests",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberFieldSettings",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberMergeHistory",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberNumberSequences",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberOutboxMessages",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberRegistrations",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberRelationships",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberStatusHistory",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberTagAssignments",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberUsers",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberTenants",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberSources",
                schema: "member");

            migrationBuilder.DropTable(
                name: "MemberTags",
                schema: "member");

            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_MemberNumber",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_MergedIntoMemberId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_PublicId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_Status_MemberType_RegisteredOn",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "ActivatedOn",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "ClosureReasonCode",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "ClosureRemarks",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "IsTestRecord",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "MemberNumber",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "MemberType",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "MergedIntoMemberId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "PublicId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "RegisteredOn",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "SuspendedOn",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_Status",
                schema: "member",
                table: "MemberAccounts",
                column: "Status");
        }
    }
}
