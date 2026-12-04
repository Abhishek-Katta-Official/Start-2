using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Preferences.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PreferenceSetSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Criteria",
                schema: "preference",
                table: "PartnerPreferences",
                newName: "LegacyCriteria");

            migrationBuilder.CreateSequence(
                name: "PreferenceNumbers",
                schema: "preference");

            migrationBuilder.AddColumn<int>(
                name: "CompletionPercent",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentVersionNumber",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DraftCriteria",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EffectiveFrom",
                schema: "preference",
                table: "PartnerPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EffectiveTo",
                schema: "preference",
                table: "PartnerPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasUnpublishedChanges",
                schema: "preference",
                table: "PartnerPreferences",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                schema: "preference",
                table: "PartnerPreferences",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastConfirmedOn",
                schema: "preference",
                table: "PartnerPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublishedCriteria",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "My Partner Preferences");

            migrationBuilder.AddColumn<string>(
                name: "PreferenceNumber",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProfileId",
                schema: "preference",
                table: "PartnerPreferences",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PublishedOn",
                schema: "preference",
                table: "PartnerPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Revision",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Draft");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StatusChangedOn",
                schema: "preference",
                table: "PartnerPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Visibility",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Private");

            migrationBuilder.CreateTable(
                name: "PreferenceChangeAudits",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreferenceSetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: true),
                    FieldCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeSource = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CorrelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_PreferenceChangeAudits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreferenceConfigurationRevisions",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PublishedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_PreferenceConfigurationRevisions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreferenceFieldSettings",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FieldCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    Visible = table.Column<bool>(type: "bit", nullable: true),
                    Enabled = table.Column<bool>(type: "bit", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: true),
                    Searchable = table.Column<bool>(type: "bit", nullable: true),
                    Scorable = table.Column<bool>(type: "bit", nullable: true),
                    Modes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Operators = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DefaultMode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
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
                    table.PrimaryKey("PK_PreferenceFieldSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreferenceOutboxMessages",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    PreferenceSetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_PreferenceOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreferenceTemplates",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Criteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_PreferenceTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreferenceVersions",
                schema: "preference",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreferenceSetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Criteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangeSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PublishedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_PreferenceVersions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerPreferences_PreferenceNumber",
                schema: "preference",
                table: "PartnerPreferences",
                column: "PreferenceNumber",
                unique: true,
                filter: "[PreferenceNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerPreferences_Status_EffectiveTo",
                schema: "preference",
                table: "PartnerPreferences",
                columns: new[] { "Status", "EffectiveTo" });

            migrationBuilder.CreateIndex(
                name: "IX_PreferenceChangeAudits_PreferenceSetId_ChangedOn",
                schema: "preference",
                table: "PreferenceChangeAudits",
                columns: new[] { "PreferenceSetId", "ChangedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_PreferenceConfigurationRevisions_Scope_ScopeId_Revision",
                schema: "preference",
                table: "PreferenceConfigurationRevisions",
                columns: new[] { "Scope", "ScopeId", "Revision" },
                unique: true,
                filter: "[ScopeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PreferenceFieldSettings_Scope_ScopeId_FieldCode",
                schema: "preference",
                table: "PreferenceFieldSettings",
                columns: new[] { "Scope", "ScopeId", "FieldCode" },
                unique: true,
                filter: "[ScopeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PreferenceOutboxMessages_PublishedOn_OccurredOn",
                schema: "preference",
                table: "PreferenceOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_PreferenceVersions_PreferenceSetId_VersionNumber",
                schema: "preference",
                table: "PreferenceVersions",
                columns: new[] { "PreferenceSetId", "VersionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PreferenceChangeAudits",
                schema: "preference");

            migrationBuilder.DropTable(
                name: "PreferenceConfigurationRevisions",
                schema: "preference");

            migrationBuilder.DropTable(
                name: "PreferenceFieldSettings",
                schema: "preference");

            migrationBuilder.DropTable(
                name: "PreferenceOutboxMessages",
                schema: "preference");

            migrationBuilder.DropTable(
                name: "PreferenceTemplates",
                schema: "preference");

            migrationBuilder.DropTable(
                name: "PreferenceVersions",
                schema: "preference");

            migrationBuilder.DropIndex(
                name: "IX_PartnerPreferences_PreferenceNumber",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropIndex(
                name: "IX_PartnerPreferences_Status_EffectiveTo",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "CompletionPercent",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "CurrentVersionNumber",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "DraftCriteria",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "EffectiveTo",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "HasUnpublishedChanges",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "LastConfirmedOn",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "PublishedCriteria",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "PreferenceNumber",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "ProfileId",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "PublishedOn",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Revision",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "StatusChangedOn",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Visibility",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropSequence(
                name: "PreferenceNumbers",
                schema: "preference");

            migrationBuilder.RenameColumn(
                name: "LegacyCriteria",
                schema: "preference",
                table: "PartnerPreferences",
                newName: "Criteria");
        }
    }
}
