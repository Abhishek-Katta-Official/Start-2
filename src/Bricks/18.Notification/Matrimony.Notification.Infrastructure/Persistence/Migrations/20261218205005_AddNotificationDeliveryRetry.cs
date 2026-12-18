using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Notification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationDeliveryRetry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FailureKind",
                schema: "notification",
                table: "NotificationDeliveries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "None");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LeaseExpiresOn",
                schema: "notification",
                table: "NotificationDeliveries",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NextAttemptOn",
                schema: "notification",
                table: "NotificationDeliveries",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationDeliveries_Status_NextAttemptOn",
                schema: "notification",
                table: "NotificationDeliveries",
                columns: new[] { "Status", "NextAttemptOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationDeliveries_Status_NextAttemptOn",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.DropColumn(
                name: "FailureKind",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.DropColumn(
                name: "LeaseExpiresOn",
                schema: "notification",
                table: "NotificationDeliveries");

            migrationBuilder.DropColumn(
                name: "NextAttemptOn",
                schema: "notification",
                table: "NotificationDeliveries");
        }
    }
}
