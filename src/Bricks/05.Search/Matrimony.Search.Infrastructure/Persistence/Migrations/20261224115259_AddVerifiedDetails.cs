using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Search.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVerifiedDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerifiedTypeCodes",
                schema: "search",
                table: "CandidateSearchDocuments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerifiedTypeCodes",
                schema: "search",
                table: "CandidateSearchDocuments");
        }
    }
}
