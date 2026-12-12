using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Search.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Cycle1SearchOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ExcludeContacted",
                schema: "search",
                table: "SavedSearches",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "ActivityAudience",
                schema: "search",
                table: "CandidateSearchDocuments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastActiveOn",
                schema: "search",
                table: "CandidateSearchDocuments",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSearchDocuments_LastActiveOn",
                schema: "search",
                table: "CandidateSearchDocuments",
                column: "LastActiveOn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CandidateSearchDocuments_LastActiveOn",
                schema: "search",
                table: "CandidateSearchDocuments");

            migrationBuilder.DropColumn(
                name: "ExcludeContacted",
                schema: "search",
                table: "SavedSearches");

            migrationBuilder.DropColumn(
                name: "ActivityAudience",
                schema: "search",
                table: "CandidateSearchDocuments");

            migrationBuilder.DropColumn(
                name: "LastActiveOn",
                schema: "search",
                table: "CandidateSearchDocuments");
        }
    }
}
