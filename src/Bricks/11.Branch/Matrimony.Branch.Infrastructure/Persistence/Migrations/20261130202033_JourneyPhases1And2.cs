using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Branch.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                schema: "tenant",
                table: "BureauBranches",
                columns: new[] { "Id", "Address", "City", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "PhoneNumber", "Status", "TenantId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000301"), "Road No. 12, Banjara Hills, Hyderabad 500034", "Hyderabad", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, "Hyderabad - Banjara Hills", "+914012345678", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000302"), "Mukarampura Main Road, Karimnagar 505001", "Karimnagar", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, "Karimnagar - Mukarampura", "+918782234567", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000303"), "11th Main, Jayanagar 4th Block, Bengaluru 560011", "Bengaluru", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, "Bengaluru - Jayanagar", "+918023456789", "Active", new Guid("0193a000-0000-7000-8000-000000000200"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000301"));

            migrationBuilder.DeleteData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000302"));

            migrationBuilder.DeleteData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000303"));

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "tenant",
                table: "BureauBranches");
        }
    }
}
