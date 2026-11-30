using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Tenant.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "tenant",
                table: "BureauTenants",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                schema: "tenant",
                table: "BureauTenants",
                columns: new[] { "Id", "City", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "Status", "UpdatedBy", "UpdatedOn" },
                values: new object[] { new Guid("0193a000-0000-7000-8000-000000000200"), "Hyderabad", "SLMB", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, "Sri Lakshmi Marriage Bureau", "Active", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "tenant",
                table: "BureauTenants",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000200"));

            migrationBuilder.DropColumn(
                name: "City",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "tenant",
                table: "BureauTenants");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "tenant",
                table: "BureauTenants");
        }
    }
}
