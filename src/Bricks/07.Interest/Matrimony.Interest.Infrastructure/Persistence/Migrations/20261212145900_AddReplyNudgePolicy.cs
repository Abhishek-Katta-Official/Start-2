using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Interest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReplyNudgePolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Settings_ReplyNudgeAfterDays",
                schema: "engagement",
                table: "InterestPolicies",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<int>(
                name: "Settings_ReplyNudgeThreshold",
                schema: "engagement",
                table: "InterestPolicies",
                type: "int",
                nullable: false,
                defaultValue: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Settings_ReplyNudgeAfterDays",
                schema: "engagement",
                table: "InterestPolicies");

            migrationBuilder.DropColumn(
                name: "Settings_ReplyNudgeThreshold",
                schema: "engagement",
                table: "InterestPolicies");
        }
    }
}
