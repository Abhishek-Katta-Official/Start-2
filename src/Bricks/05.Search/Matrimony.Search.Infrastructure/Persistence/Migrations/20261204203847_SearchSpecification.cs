using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Search.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SearchSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavedSearches_Status",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.AddColumn<string>(
                name: "AlertFrequency",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                schema: "search",
                table: "SavedSearches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Filters",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KnownCandidateIds",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastAlertedOn",
                schema: "search",
                table: "SavedSearches",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastExecutedOn",
                schema: "search",
                table: "SavedSearches",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastPreferenceVersion",
                schema: "search",
                table: "SavedSearches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastResultCount",
                schema: "search",
                table: "SavedSearches",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                schema: "search",
                table: "SavedSearches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Sort",
                schema: "search",
                table: "SavedSearches",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "CandidateSearchDocuments",
                schema: "search",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CandidateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProfileNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProfileStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    MemberStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDiscoverable = table.Column<bool>(type: "bit", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Initials = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SourceVersion = table.Column<int>(type: "int", nullable: false),
                    JoinedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ProfileUpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IndexedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ProjectionVersion = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Caste = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Community = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CompletionPercent = table.Column<int>(type: "int", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Diet = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Drinking = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Education = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EducationField = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmploymentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FamilyStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FamilyType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FamilyValues = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FitnessLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HasChildren = table.Column<bool>(type: "bit", nullable: true),
                    HasHoroscope = table.Column<bool>(type: "bit", nullable: false),
                    HasPhoto = table.Column<bool>(type: "bit", nullable: false),
                    HeightCm = table.Column<int>(type: "int", nullable: true),
                    IncomeRange = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Industry = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ManglikStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MotherTongue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Nakshatra = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NativePlace = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Rashi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Smoking = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WorkCountry = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_CandidateSearchDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchConfigurationRevisions",
                schema: "search",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RevisionNumber = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OverrideCount = table.Column<int>(type: "int", nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
                    table.PrimaryKey("PK_SearchConfigurationRevisions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchExecutions",
                schema: "search",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActorKind = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SavedSearchId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PreferenceVersionNumber = table.Column<int>(type: "int", nullable: true),
                    ConfigurationVersion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Filters = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sort = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Page = table.Column<int>(type: "int", nullable: false),
                    PageSize = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ResultCount = table.Column<int>(type: "int", nullable: false),
                    DurationMs = table.Column<int>(type: "int", nullable: false),
                    ExecutedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsHiddenFromHistory = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_SearchExecutions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchFieldSettings",
                schema: "search",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FieldCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    Visible = table.Column<bool>(type: "bit", nullable: true),
                    Enabled = table.Column<bool>(type: "bit", nullable: true),
                    Operators = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ConfigurationVersion = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SearchFieldSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedSearches_OwnerUserId_Status",
                schema: "search",
                table: "SavedSearches",
                columns: new[] { "OwnerUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSearchDocuments_CandidateUserId",
                schema: "search",
                table: "CandidateSearchDocuments",
                column: "CandidateUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSearchDocuments_IsDiscoverable_ProfileUpdatedOn",
                schema: "search",
                table: "CandidateSearchDocuments",
                columns: new[] { "IsDiscoverable", "ProfileUpdatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSearchDocuments_TenantId_BranchId",
                schema: "search",
                table: "CandidateSearchDocuments",
                columns: new[] { "TenantId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_SearchConfigurationRevisions_Scope_ScopeId_RevisionNumber",
                schema: "search",
                table: "SearchConfigurationRevisions",
                columns: new[] { "Scope", "ScopeId", "RevisionNumber" },
                unique: true,
                filter: "[ScopeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SearchExecutions_MemberUserId_ExecutedOn",
                schema: "search",
                table: "SearchExecutions",
                columns: new[] { "MemberUserId", "ExecutedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SearchExecutions_RequestedByUserId_ExecutedOn",
                schema: "search",
                table: "SearchExecutions",
                columns: new[] { "RequestedByUserId", "ExecutedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SearchFieldSettings_Scope_ScopeId_FieldCode",
                schema: "search",
                table: "SearchFieldSettings",
                columns: new[] { "Scope", "ScopeId", "FieldCode" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidateSearchDocuments",
                schema: "search");

            migrationBuilder.DropTable(
                name: "SearchConfigurationRevisions",
                schema: "search");

            migrationBuilder.DropTable(
                name: "SearchExecutions",
                schema: "search");

            migrationBuilder.DropTable(
                name: "SearchFieldSettings",
                schema: "search");

            migrationBuilder.DropIndex(
                name: "IX_SavedSearches_OwnerUserId_Status",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "AlertFrequency",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "Filters",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "KnownCandidateIds",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "LastAlertedOn",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "LastExecutedOn",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "LastPreferenceVersion",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "LastResultCount",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "Mode",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "Sort",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.CreateIndex(
                name: "IX_SavedSearches_Status",
                schema: "search",
                table: "SavedSearches",
                column: "Status");
        }
    }
}
