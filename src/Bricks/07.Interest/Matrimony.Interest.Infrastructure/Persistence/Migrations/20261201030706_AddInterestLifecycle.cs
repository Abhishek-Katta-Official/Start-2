using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Interest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInterestLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_Status",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ExpiresOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "Message",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReceiverUserId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RespondedByUserId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RespondedOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SenderUserId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SentByUserId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SentOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateTable(
                name: "EngagementSettings",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestExpiryDays = table.Column<int>(type: "int", nullable: false),
                    CoolingOffDays = table.Column<int>(type: "int", nullable: false),
                    FreeDailyInterestLimit = table.Column<int>(type: "int", nullable: false),
                    PaidDailyInterestLimit = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_EngagementSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "ReceiverUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_SenderUserId_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "SenderUserId", "ReceiverUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_Status_ExpiresOn",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "Status", "ExpiresOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EngagementSettings",
                schema: "engagement");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_SenderUserId_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_Status_ExpiresOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ExpiresOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "Message",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ReceiverUserId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "RespondedByUserId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "RespondedOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "SenderUserId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "SentByUserId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "SentOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_Status",
                schema: "engagement",
                table: "InterestRequests",
                column: "Status");
        }
    }
}
