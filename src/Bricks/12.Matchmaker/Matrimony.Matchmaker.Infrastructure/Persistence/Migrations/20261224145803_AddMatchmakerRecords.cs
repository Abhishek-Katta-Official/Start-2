using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchmakerRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "matchmaker",
                table: "MatchmakerStaff");

            migrationBuilder.AlterColumn<string>(
                name: "Detail",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "matchmaker",
                table: "MatchmakerStaff",
                column: "UserId",
                unique: true,
                filter: "[Status] <> N'Archived' AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerActivities_MatchmakerId",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                column: "MatchmakerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "matchmaker",
                table: "MatchmakerStaff");

            migrationBuilder.DropIndex(
                name: "IX_MatchmakerActivities_MatchmakerId",
                schema: "matchmaker",
                table: "MatchmakerActivities");

            migrationBuilder.AlterColumn<string>(
                name: "Detail",
                schema: "matchmaker",
                table: "MatchmakerActivities",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "matchmaker",
                table: "MatchmakerStaff",
                column: "UserId");
        }
    }
}
