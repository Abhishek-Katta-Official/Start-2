using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLastActiveOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastActiveOn",
                schema: "identity",
                table: "UserAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000100"),
                column: "LastActiveOn",
                value: null);

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000101"),
                column: "LastActiveOn",
                value: null);

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000102"),
                column: "LastActiveOn",
                value: null);

            migrationBuilder.UpdateData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000103"),
                column: "LastActiveOn",
                value: null);

            migrationBuilder.Sql("UPDATE [identity].[UserAccounts] SET [LastActiveOn] = [LastSignInOn] WHERE [LastActiveOn] IS NULL AND [LastSignInOn] IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_LastActiveOn",
                schema: "identity",
                table: "UserAccounts",
                column: "LastActiveOn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAccounts_LastActiveOn",
                schema: "identity",
                table: "UserAccounts");

            migrationBuilder.DropColumn(
                name: "LastActiveOn",
                schema: "identity",
                table: "UserAccounts");
        }
    }
}
