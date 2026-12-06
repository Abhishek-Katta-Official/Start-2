using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivacySafetyAuthority : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbuseReports",
                schema: "privacy");

            migrationBuilder.DropIndex(
                name: "IX_MemberBlocks_BlockedUserId",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.AddColumn<string>(
                name: "ReasonCode",
                schema: "privacy",
                table: "MemberBlocks",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RevokedByUserId",
                schema: "privacy",
                table: "MemberBlocks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RevokedOn",
                schema: "privacy",
                table: "MemberBlocks",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "privacy",
                table: "MemberBlocks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.CreateTable(
                name: "ConsentPurposes",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    CurrentTextVersion = table.Column<int>(type: "int", nullable: false),
                    AllowedChannels = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValidityDays = table.Column<int>(type: "int", nullable: true),
                    EffectiveFrom = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EffectiveTo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_ConsentPurposes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsentRecords",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurposeCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TextVersion = table.Column<int>(type: "int", nullable: false),
                    CapturedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CapturedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvidenceReference = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    WithdrawnOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_ConsentRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsentTexts",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurposeCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Wording = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PublishedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_ConsentTexts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataSubjectRequests",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    RequestedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DueOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CompletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    VerificationReference = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DecisionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HandledByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_DataSubjectRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModerationCases",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReportCount = table.Column<int>(type: "int", nullable: false),
                    AssignedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RestrictedNotes = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: true),
                    ActionTaken = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ResolutionCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    SubjectTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubjectBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OpenedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ResolvedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_ModerationCases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrivacyAuditEntries",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ResourceType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Result = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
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
                    table.PrimaryKey("PK_PrivacyAuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrivacyPreferences",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileDiscoverability = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PhotoVisibility = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ContactVisibility = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OnlineStatusVisibility = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastSeenVisibility = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
                    table.PrimaryKey("PK_PrivacyPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrivacySafetyOutboxMessages",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    EventVersion = table.Column<int>(type: "int", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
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
                    table.PrimaryKey("PK_PrivacySafetyOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SafetyReports",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReporterUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RelatedResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EvidenceReferences = table.Column<string>(type: "nvarchar(1505)", maxLength: 1505, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ModerationCaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubjectTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubjectBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubmittedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ResolvedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_SafetyReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SafetyRestrictions",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RestrictionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: true),
                    StartsOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EndsOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EndedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IssuedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ModerationCaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AppealStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppealStatement = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AppealedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AppealDecidedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AppealDecisionReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_SafetyRestrictions", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "privacy",
                table: "ConsentPurposes",
                columns: new[] { "Id", "AllowedChannels", "Category", "Code", "CreatedBy", "CreatedOn", "CurrentTextVersion", "DeletedBy", "DeletedOn", "Description", "DisplayOrder", "EffectiveFrom", "EffectiveTo", "IsDeleted", "IsRequired", "Name", "UpdatedBy", "UpdatedOn", "ValidityDays" },
                values: new object[,]
                {
                    { new Guid("019b0000-0000-7000-8000-000000000101"), "Web,Mobile,Branch,Admin", "Essential", "TERMS", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "The rules for using the platform.", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, true, "Terms of service", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000102"), "Web,Mobile,Branch,Admin", "Essential", "PRIVACY_NOTICE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "How the platform collects and uses your personal data.", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, true, "Privacy notice", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000103"), "Web,Mobile,Branch,Admin", "ProfileVisibility", "PROFILE_VISIBILITY", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Lets eligible members discover and view your published profile.", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Show my profile to eligible members", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000104"), "Web,Mobile,Branch", "Marketing", "MARKETING_EMAIL", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Plans, offers and events sent by email.", 4, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Offers by email", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000105"), "Web,Mobile,Branch", "Marketing", "MARKETING_SMS", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Plans, offers and events sent by text message.", 5, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Offers by SMS", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000106"), "Web,Mobile,Branch", "Marketing", "MARKETING_WHATSAPP", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Plans, offers and events sent on WhatsApp.", 6, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Offers on WhatsApp", null, null, null },
                    { new Guid("019b0000-0000-7000-8000-000000000107"), "Web,Mobile,Branch,Admin", "Verification", "VERIFICATION_CHECKS", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Lets the bureau check the documents and details you submit for verification.", 7, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Verification checks", null, null, 365 },
                    { new Guid("019b0000-0000-7000-8000-000000000108"), "Web,Mobile,Branch", "Analytics", "PRODUCT_ANALYTICS", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, null, null, "Lets the platform measure how features are used, without selling your data.", 8, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, false, "Product analytics", null, null, null }
                });

            migrationBuilder.InsertData(
                schema: "privacy",
                table: "ConsentTexts",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PublishedByUserId", "PublishedOn", "PurposeCode", "UpdatedBy", "UpdatedOn", "Version", "Wording" },
                values: new object[,]
                {
                    { new Guid("019b0000-0000-7000-8000-000000000201"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "TERMS", null, null, 1, "I agree to the terms of service of the platform and of the bureau that serves me." },
                    { new Guid("019b0000-0000-7000-8000-000000000202"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "PRIVACY_NOTICE", null, null, 1, "I have read the privacy notice and understand how my personal data is used." },
                    { new Guid("019b0000-0000-7000-8000-000000000203"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "PROFILE_VISIBILITY", null, null, 1, "Show my published profile to members who are eligible to see it. I can hide it at any time." },
                    { new Guid("019b0000-0000-7000-8000-000000000204"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "MARKETING_EMAIL", null, null, 1, "Send me plans, offers and events by email. I can stop this at any time." },
                    { new Guid("019b0000-0000-7000-8000-000000000205"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "MARKETING_SMS", null, null, 1, "Send me plans, offers and events by SMS. I can stop this at any time." },
                    { new Guid("019b0000-0000-7000-8000-000000000206"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "MARKETING_WHATSAPP", null, null, 1, "Send me plans, offers and events on WhatsApp. I can stop this at any time." },
                    { new Guid("019b0000-0000-7000-8000-000000000207"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "VERIFICATION_CHECKS", null, null, 1, "Check the documents and details I submit for verification, only for that purpose." },
                    { new Guid("019b0000-0000-7000-8000-000000000208"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "PRODUCT_ANALYTICS", null, null, 1, "Measure how I use features so the platform can improve them." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberBlocks_BlockedUserId_Status",
                schema: "privacy",
                table: "MemberBlocks",
                columns: new[] { "BlockedUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsentPurposes_Code",
                schema: "privacy",
                table: "ConsentPurposes",
                column: "Code",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentRecords_SubjectUserId_PurposeCode_CapturedOn",
                schema: "privacy",
                table: "ConsentRecords",
                columns: new[] { "SubjectUserId", "PurposeCode", "CapturedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsentTexts_PurposeCode_Version",
                schema: "privacy",
                table: "ConsentTexts",
                columns: new[] { "PurposeCode", "Version" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DataSubjectRequests_Status_DueOn",
                schema: "privacy",
                table: "DataSubjectRequests",
                columns: new[] { "Status", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_DataSubjectRequests_SubjectUserId_RequestType_Status",
                schema: "privacy",
                table: "DataSubjectRequests",
                columns: new[] { "SubjectUserId", "RequestType", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationCases_Status_Severity_OpenedOn",
                schema: "privacy",
                table: "ModerationCases",
                columns: new[] { "Status", "Severity", "OpenedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationCases_SubjectUserId_CaseType",
                schema: "privacy",
                table: "ModerationCases",
                columns: new[] { "SubjectUserId", "CaseType" });

            migrationBuilder.CreateIndex(
                name: "IX_PrivacyAuditEntries_OccurredOn",
                schema: "privacy",
                table: "PrivacyAuditEntries",
                column: "OccurredOn");

            migrationBuilder.CreateIndex(
                name: "IX_PrivacyAuditEntries_SubjectUserId_OccurredOn",
                schema: "privacy",
                table: "PrivacyAuditEntries",
                columns: new[] { "SubjectUserId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_PrivacyPreferences_ProfileDiscoverability",
                schema: "privacy",
                table: "PrivacyPreferences",
                column: "ProfileDiscoverability");

            migrationBuilder.CreateIndex(
                name: "IX_PrivacyPreferences_SubjectUserId",
                schema: "privacy",
                table: "PrivacyPreferences",
                column: "SubjectUserId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PrivacySafetyOutboxMessages_PublishedOn_OccurredOn",
                schema: "privacy",
                table: "PrivacySafetyOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SafetyReports_ModerationCaseId",
                schema: "privacy",
                table: "SafetyReports",
                column: "ModerationCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_SafetyReports_ReporterUserId_SubmittedOn",
                schema: "privacy",
                table: "SafetyReports",
                columns: new[] { "ReporterUserId", "SubmittedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SafetyRestrictions_Status_EndsOn",
                schema: "privacy",
                table: "SafetyRestrictions",
                columns: new[] { "Status", "EndsOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SafetyRestrictions_SubjectUserId_Status",
                schema: "privacy",
                table: "SafetyRestrictions",
                columns: new[] { "SubjectUserId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsentPurposes",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "ConsentRecords",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "ConsentTexts",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "DataSubjectRequests",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "ModerationCases",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "PrivacyAuditEntries",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "PrivacyPreferences",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "PrivacySafetyOutboxMessages",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "SafetyReports",
                schema: "privacy");

            migrationBuilder.DropTable(
                name: "SafetyRestrictions",
                schema: "privacy");

            migrationBuilder.DropIndex(
                name: "IX_MemberBlocks_BlockedUserId_Status",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.DropColumn(
                name: "ReasonCode",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.DropColumn(
                name: "RevokedByUserId",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.DropColumn(
                name: "RevokedOn",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "privacy",
                table: "MemberBlocks");

            migrationBuilder.CreateTable(
                name: "AbuseReports",
                schema: "privacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbuseReports", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberBlocks_BlockedUserId",
                schema: "privacy",
                table: "MemberBlocks",
                column: "BlockedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AbuseReports_Status",
                schema: "privacy",
                table: "AbuseReports",
                column: "Status");
        }
    }
}
