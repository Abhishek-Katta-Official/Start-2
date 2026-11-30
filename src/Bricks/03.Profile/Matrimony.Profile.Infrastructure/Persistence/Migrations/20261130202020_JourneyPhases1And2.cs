using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Profile.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_Status",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.AddColumn<string>(
                name: "AboutMe",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlternatePhone",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnnualIncomeRange",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Caste",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Community",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                schema: "profile",
                table: "MemberProfiles",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Diet",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Drinking",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationField",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Employer",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyType",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FamilyValues",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherOccupation",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeightCm",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HighestEducation",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncomeVisibility",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherOccupation",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherTongue",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Occupation",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                schema: "profile",
                table: "MemberProfiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Religion",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedByUserId",
                schema: "profile",
                table: "MemberProfiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReviewedOn",
                schema: "profile",
                table: "MemberProfiles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SiblingCount",
                schema: "profile",
                table: "MemberProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Smoking",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "profile",
                table: "MemberProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SubmittedOn",
                schema: "profile",
                table: "MemberProfiles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_City",
                schema: "profile",
                table: "MemberProfiles",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_OwnerUserId",
                schema: "profile",
                table: "MemberProfiles",
                column: "OwnerUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_Religion",
                schema: "profile",
                table: "MemberProfiles",
                column: "Religion");

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_Status_Gender_DateOfBirth",
                schema: "profile",
                table: "MemberProfiles",
                columns: new[] { "Status", "Gender", "DateOfBirth" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_City",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_OwnerUserId",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_Religion",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropIndex(
                name: "IX_MemberProfiles_Status_Gender_DateOfBirth",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "AboutMe",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "AlternatePhone",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "AnnualIncomeRange",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Caste",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Community",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Country",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Diet",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Drinking",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "EducationField",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Employer",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FamilyType",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FamilyValues",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FatherName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FatherOccupation",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "HeightCm",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "HighestEducation",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "IncomeVisibility",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MotherName",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MotherOccupation",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "MotherTongue",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Occupation",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Religion",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "ReviewedOn",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "SiblingCount",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "Smoking",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.DropColumn(
                name: "SubmittedOn",
                schema: "profile",
                table: "MemberProfiles");

            migrationBuilder.CreateIndex(
                name: "IX_MemberProfiles_Status",
                schema: "profile",
                table: "MemberProfiles",
                column: "Status");
        }
    }
}
