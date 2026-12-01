using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Shortlist.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShortlistNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShortlistEntries_Status",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.AddColumn<Guid>(
                name: "AddedByUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Note",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ShortlistSettings",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FreeLimit = table.Column<int>(type: "int", nullable: false),
                    PaidLimit = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ShortlistSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistEntries_OwnerUserId_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                columns: new[] { "OwnerUserId", "CandidateUserId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShortlistSettings",
                schema: "engagement");

            migrationBuilder.DropIndex(
                name: "IX_ShortlistEntries_OwnerUserId_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "AddedByUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "Note",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistEntries_Status",
                schema: "engagement",
                table: "ShortlistEntries",
                column: "Status");
        }
    }
}
