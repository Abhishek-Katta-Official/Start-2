using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Profile.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProfileBrickSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "ProfileNumbers",
                schema: "profile");

            migrationBuilder.AlterColumn<string>(
                name: "Employer",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AboutMe",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedPhotoCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ArchivedOn",
                schema: "profile",
                table: "MemberProfiles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BirthPlace",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "BirthTime",
                schema: "profile",
                table: "MemberProfiles",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BirthTimeAccuracy",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BrothersCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChildrenLivingWith",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompletionPercent",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentType",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyIncomeRange",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyStatus",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FitnessLevel",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gotra",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Headline",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hobbies",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoroscopeNotes",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncomeCurrency",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncomeDisclosure",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IncomeMaximum",
                schema: "profile",
                table: "MemberProfiles",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IncomeMinimum",
                schema: "profile",
                table: "MemberProfiles",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Industry",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Interests",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsHoroscopeAvailable",
                schema: "profile",
                table: "MemberProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReviewRequired",
                schema: "profile",
                table: "MemberProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagedBy",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ManglikStatus",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MarriedBrothersCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MarriedSistersCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NativePlace",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfChildren",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Pada",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhysicalStatus",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfileFor",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProfileNumber",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PublishedOn",
                schema: "profile",
                table: "MemberProfiles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublishedVersionNumber",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "QualityScore",
                schema: "profile",
                table: "MemberProfiles",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Rashi",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReligiousPractice",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SistersCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubCommunity",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnpublishReason",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UnpublishedOn",
                schema: "profile",
                table: "MemberProfiles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionNumber",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WorkCity",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkCountry",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProfileDocuments",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    ApprovalStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UploadedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_ProfileDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileEducations",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Level = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Qualification = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Institution = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    University = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    CompletionYear = table.Column<int>(type: "int", nullable: true),
                    IsCurrentlyStudying = table.Column<bool>(type: "bit", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ProfileEducations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileEducations_MemberProfiles_ProfileId",
                        column: x => x.ProfileId,
                        principalSchema: "profile",
                        principalTable: "MemberProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfileFieldSettings",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FieldCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    Visible = table.Column<bool>(type: "bit", nullable: true),
                    Editable = table.Column<bool>(type: "bit", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: true),
                    PubliclyVisible = table.Column<bool>(type: "bit", nullable: true),
                    Searchable = table.Column<bool>(type: "bit", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    MinLength = table.Column<int>(type: "int", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    Pattern = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_ProfileFieldSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileMedia",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MediaType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ApprovalStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Visibility = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UploadedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_ProfileMedia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileOutboxMessages",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ProfileOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfileVersions",
                schema: "profile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangedSection = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ChangeSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Snapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ProfileVersions", x => x.Id);
                });

            migrationBuilder.Sql(@"UPDATE [profile].[MemberProfiles] SET [ProfileNumber] = CONCAT('PRF-', FORMAT(NEXT VALUE FOR [profile].[ProfileNumbers], '000000')) WHERE [ProfileNumber] = '';");
            migrationBuilder.Sql(@"UPDATE [profile].[MemberProfiles] SET [ProfileFor] = 'Self' WHERE [ProfileFor] = '';");
            migrationBuilder.Sql(@"UPDATE [profile].[MemberProfiles] SET [ManagedBy] = 'Member' WHERE [ManagedBy] = '';");
            migrationBuilder.Sql(@"UPDATE [profile].[MemberProfiles] SET [VersionNumber] = 1 WHERE [VersionNumber] = 0;");
            migrationBuilder.Sql(@"UPDATE [profile].[MemberProfiles] SET [PublishedOn] = COALESCE([ReviewedOn], [UpdatedOn], [CreatedOn]), [PublishedVersionNumber] = 1 WHERE [Status] = 'Published' AND [PublishedOn] IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_ProfileNumber",
                schema: "profile",
                table: "MemberProfiles",
                column: "ProfileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocuments_ProfileId_ApprovalStatus",
                schema: "profile",
                table: "ProfileDocuments",
                columns: new[] { "ProfileId", "ApprovalStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileEducations_ProfileId",
                schema: "profile",
                table: "ProfileEducations",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileFieldSettings_Scope_ScopeId_FieldCode",
                schema: "profile",
                table: "ProfileFieldSettings",
                columns: new[] { "Scope", "ScopeId", "FieldCode" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMedia_ProfileId_DisplayOrder",
                schema: "profile",
                table: "ProfileMedia",
                columns: new[] { "ProfileId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOutboxMessages_PublishedOn_OccurredOn",
                schema: "profile",
                table: "ProfileOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileVersions_ProfileId_VersionNumber",
                schema: "profile",
                table: "ProfileVersions",
                columns: new[] { "ProfileId", "VersionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfileDocuments",
                schema: "profile");

            migrationBuilder.DropTable(
                name: "ProfileEducations",
                schema: "profile");

            migrationBuilder.DropTable(
                name: "ProfileFieldSettings",
                schema: "profile");

            migrationBuilder.DropTable(
                name: "ProfileMedia",
                schema: "profile");

            migrationBuilder.DropTable(
                name: "ProfileOutboxMessages",
                schema: "profile");

            migrationBuilder.DropTable(
                name: "ProfileVersions",
                schema: "profile");

            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_ProfileNumber",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ApprovedPhotoCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ArchivedOn",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "BirthPlace",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "BirthTime",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "BirthTimeAccuracy",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "BrothersCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ChildrenLivingWith",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "CompletionPercent",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "EmploymentType",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FamilyIncomeRange",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FamilyStatus",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FitnessLevel",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Gotra",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Headline",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Hobbies",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "HoroscopeNotes",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IncomeCurrency",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IncomeDisclosure",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IncomeMaximum",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IncomeMinimum",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Industry",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Interests",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IsHoroscopeAvailable",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IsReviewRequired",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ManagedBy",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ManglikStatus",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MarriedBrothersCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MarriedSistersCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "NativePlace",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "NumberOfChildren",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Pada",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "PhysicalStatus",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ProfileFor",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ProfileNumber",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "PublishedOn",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "PublishedVersionNumber",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "QualityScore",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Rashi",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ReligiousPractice",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "SistersCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "SubCommunity",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "UnpublishReason",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "UnpublishedOn",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "VersionNumber",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "WorkCity",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "WorkCountry",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropSequence(
                name: "ProfileNumbers",
                schema: "profile");

            migrationBuilder.AlterColumn<string>(
                name: "Employer",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AboutMe",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3000)",
                oldMaxLength: 3000,
                oldNullable: true);
        }
    }
}
