using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastSignInOn",
                schema: "identity",
                table: "UserAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "identity",
                table: "UserAccounts",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                schema: "identity",
                table: "UserAccounts",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "OtpChallenges",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    CodeHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FailedAttempts = table.Column<int>(type: "int", nullable: false),
                    ConsumedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtpChallenges", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "UserAccounts",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "LastSignInOn", "PhoneNumber", "Role", "Status", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000100"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, "+919000000000", "PlatformAdmin", "Active", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000101"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, "+919000000001", "Matchmaker", "Active", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000102"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, "+919000000002", "Matchmaker", "Active", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000103"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, null, "+919000000003", "Matchmaker", "Active", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_PhoneNumber",
                schema: "identity",
                table: "UserAccounts",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OtpChallenges_PhoneNumber",
                schema: "identity",
                table: "OtpChallenges",
                column: "PhoneNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OtpChallenges",
                schema: "identity");

            migrationBuilder.DropIndex(
                name: "IX_UserAccounts_PhoneNumber",
                schema: "identity",
                table: "UserAccounts");

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000100"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000101"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000102"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000103"));

            migrationBuilder.DropColumn(
                name: "LastSignInOn",
                schema: "identity",
                table: "UserAccounts");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "identity",
                table: "UserAccounts");

            migrationBuilder.DropColumn(
                name: "Role",
                schema: "identity",
                table: "UserAccounts");
        }
    }
}
