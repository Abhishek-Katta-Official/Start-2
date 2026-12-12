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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExcludeContacted",
                schema: "search",
                table: "SavedSearches");
        }
    }
}
