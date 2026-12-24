using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchmakerRevision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Revision",
                schema: "matchmaker",
                table: "MatchmakerStaff",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000401"),
                column: "Revision",
                value: 0);

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000402"),
                column: "Revision",
                value: 0);

            migrationBuilder.UpdateData(
                schema: "matchmaker",
                table: "MatchmakerStaff",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000403"),
                column: "Revision",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Revision",
                schema: "matchmaker",
                table: "MatchmakerStaff");
        }
    }
}
