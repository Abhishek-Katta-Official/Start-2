using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Shortlist.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShortlistOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowComparison",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowCustomTags",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowNotes",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowReminders",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxCandidatesForComparison",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 4);

            migrationBuilder.AddColumn<int>(
                name: "MaxNotesPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 20);

            migrationBuilder.AddColumn<int>(
                name: "MaxRemindersPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<int>(
                name: "MaxTagsPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "MaxTagsPerMember",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<int>(
                name: "NoteMaxLength",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 1000);

            migrationBuilder.CreateTable(
                name: "ShortlistActivities",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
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
                    table.PrimaryKey("PK_ShortlistActivities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShortlistNotes",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    WrittenOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EditedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_ShortlistNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShortlistNotes_ShortlistEntries_ShortlistEntryId",
                        column: x => x.ShortlistEntryId,
                        principalSchema: "engagement",
                        principalTable: "ShortlistEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShortlistOutboxMessages",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CandidateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ShortlistOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShortlistReminders",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReminderType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RemindAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TimeZoneId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SentOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ClosedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_ShortlistReminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShortlistReminders_ShortlistEntries_ShortlistEntryId",
                        column: x => x.ShortlistEntryId,
                        principalSchema: "engagement",
                        principalTable: "ShortlistEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShortlistTags",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ShortlistTags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShortlistItemTags",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortlistEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ShortlistItemTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShortlistItemTags_ShortlistEntries_ShortlistEntryId",
                        column: x => x.ShortlistEntryId,
                        principalSchema: "engagement",
                        principalTable: "ShortlistEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShortlistItemTags_ShortlistTags_TagId",
                        column: x => x.TagId,
                        principalSchema: "engagement",
                        principalTable: "ShortlistTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistActivities_ShortlistEntryId_OccurredOn",
                schema: "engagement",
                table: "ShortlistActivities",
                columns: new[] { "ShortlistEntryId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistActivities_ShortlistId_OccurredOn",
                schema: "engagement",
                table: "ShortlistActivities",
                columns: new[] { "ShortlistId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistItemTags_OwnerUserId",
                schema: "engagement",
                table: "ShortlistItemTags",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistItemTags_ShortlistEntryId_TagId",
                schema: "engagement",
                table: "ShortlistItemTags",
                columns: new[] { "ShortlistEntryId", "TagId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistItemTags_TagId",
                schema: "engagement",
                table: "ShortlistItemTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistNotes_OwnerUserId",
                schema: "engagement",
                table: "ShortlistNotes",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistNotes_ShortlistEntryId_WrittenOn",
                schema: "engagement",
                table: "ShortlistNotes",
                columns: new[] { "ShortlistEntryId", "WrittenOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistOutboxMessages_PublishedOn_OccurredOn",
                schema: "engagement",
                table: "ShortlistOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistReminders_OwnerUserId_Status",
                schema: "engagement",
                table: "ShortlistReminders",
                columns: new[] { "OwnerUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistReminders_ShortlistEntryId",
                schema: "engagement",
                table: "ShortlistReminders",
                column: "ShortlistEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistReminders_Status_RemindAtUtc",
                schema: "engagement",
                table: "ShortlistReminders",
                columns: new[] { "Status", "RemindAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistTags_OwnerUserId_Name",
                schema: "engagement",
                table: "ShortlistTags",
                columns: new[] { "OwnerUserId", "Name" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShortlistActivities",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "ShortlistItemTags",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "ShortlistNotes",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "ShortlistOutboxMessages",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "ShortlistReminders",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "ShortlistTags",
                schema: "engagement");

            migrationBuilder.DropColumn(
                name: "AllowComparison",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "AllowCustomTags",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "AllowNotes",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "AllowReminders",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "MaxCandidatesForComparison",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "MaxNotesPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "MaxRemindersPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "MaxTagsPerCandidate",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "MaxTagsPerMember",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "NoteMaxLength",
                schema: "engagement",
                table: "ShortlistSettings");
        }
    }
}
