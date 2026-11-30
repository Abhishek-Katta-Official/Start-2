using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Member.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "member",
                table: "MemberAccounts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreationMode",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "MatchmakerId",
                schema: "member",
                table: "MemberAccounts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchmakingPath",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProfileFor",
                schema: "member",
                table: "MemberAccounts",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "member",
                table: "MemberAccounts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_MatchmakerId",
                schema: "member",
                table: "MemberAccounts",
                column: "MatchmakerId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_UserId",
                schema: "member",
                table: "MemberAccounts",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_MatchmakerId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_UserId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "CreationMode",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "MatchmakerId",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "MatchmakingPath",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "ProfileFor",
                schema: "member",
                table: "MemberAccounts");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "member",
                table: "MemberAccounts");
        }
    }
}
