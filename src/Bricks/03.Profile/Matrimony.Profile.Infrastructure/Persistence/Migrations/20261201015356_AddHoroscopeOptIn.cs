using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Profile.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHoroscopeOptIn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BirthStar",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasHoroscopeOptIn",
                schema: "profile",
                table: "MemberProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthStar",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "HasHoroscopeOptIn",
                schema: "profile",
                table: "MemberProfiles");
        }
    }
}
