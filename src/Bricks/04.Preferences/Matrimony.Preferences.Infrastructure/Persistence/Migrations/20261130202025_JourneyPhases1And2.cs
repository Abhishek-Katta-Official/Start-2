using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Preferences.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerPreferences_Status",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.AddColumn<string>(
                name: "Cities",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Educations",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatuses",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<int>(
                name: "MaxAge",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxHeightCm",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinAge",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinHeightCm",
                schema: "preference",
                table: "PartnerPreferences",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherTongues",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                schema: "preference",
                table: "PartnerPreferences",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Religions",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerPreferences_OwnerUserId",
                schema: "preference",
                table: "PartnerPreferences",
                column: "OwnerUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerPreferences_OwnerUserId",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Cities",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Educations",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MaritalStatuses",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MaxAge",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MaxHeightCm",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MinAge",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MinHeightCm",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "MotherTongues",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.DropColumn(
                name: "Religions",
                schema: "preference",
                table: "PartnerPreferences");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerPreferences_Status",
                schema: "preference",
                table: "PartnerPreferences",
                column: "Status");
        }
    }
}
