using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Preferences.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeLegacyCriteriaNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "LegacyCriteria",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "LegacyCriteria",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
