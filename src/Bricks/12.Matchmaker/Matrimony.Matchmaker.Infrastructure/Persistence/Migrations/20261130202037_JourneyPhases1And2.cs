using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "crm",
                table: "MatchmakerStaff",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                schema: "crm",
                table: "MatchmakerStaff",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Languages",
                schema: "crm",
                table: "MatchmakerStaff",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "crm",
                table: "MatchmakerStaff",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "YearsOfExperience",
                schema: "crm",
                table: "MatchmakerStaff",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                schema: "crm",
                table: "MatchmakerStaff",
                columns: new[] { "Id", "BranchId", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "DisplayName", "IsDeleted", "Languages", "Status", "TenantId", "UpdatedBy", "UpdatedOn", "UserId", "YearsOfExperience" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000401"), new Guid("0193a000-0000-7000-8000-000000000301"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Lakshmi P.", false, "Telugu, Hindi, English", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null, new Guid("0193a000-0000-7000-8000-000000000101"), 12 },
                    { new Guid("0193a000-0000-7000-8000-000000000402"), new Guid("0193a000-0000-7000-8000-000000000302"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Kiran V.", false, "Telugu, English", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null, new Guid("0193a000-0000-7000-8000-000000000102"), 7 },
                    { new Guid("0193a000-0000-7000-8000-000000000403"), new Guid("0193a000-0000-7000-8000-000000000303"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Anitha R.", false, "Kannada, Telugu, English", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null, new Guid("0193a000-0000-7000-8000-000000000103"), 9 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerStaff_BranchId",
                schema: "crm",
                table: "MatchmakerStaff",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "crm",
                table: "MatchmakerStaff",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MatchmakerStaff_BranchId",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DropIndex(
                name: "IX_MatchmakerStaff_UserId",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DeleteData(
                schema: "crm",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000401"));

            migrationBuilder.DeleteData(
                schema: "crm",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000402"));

            migrationBuilder.DeleteData(
                schema: "crm",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000403"));

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DropColumn(
                name: "Languages",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "crm",
                table: "MatchmakerStaff");

            migrationBuilder.DropColumn(
                name: "YearsOfExperience",
                schema: "crm",
                table: "MatchmakerStaff");
        }
    }
}
