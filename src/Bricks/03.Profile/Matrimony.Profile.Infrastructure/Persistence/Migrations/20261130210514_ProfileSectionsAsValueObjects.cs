using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Profile.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProfileSectionsAsValueObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_Status",
                schema: "profile",
                table: "MemberProfiles",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_Status",
                schema: "profile",
                table: "MemberProfiles");
        }
    }
}
