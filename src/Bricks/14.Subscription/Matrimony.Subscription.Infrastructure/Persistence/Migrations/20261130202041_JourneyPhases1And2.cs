using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Subscription.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class JourneyPhases1And2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PlanSubscriptions_Status",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EndsOn",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kind",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "MatchmakerId",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PlanCode",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StartsOn",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateTable(
                name: "SubscriptionPlans",
                schema: "commerce",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Tagline = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    PriceLabel = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PriceInRupees = table.Column<int>(type: "int", nullable: true),
                    Kind = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FeatureCodes = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "commerce",
                table: "SubscriptionPlans",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "DurationDays", "FeatureCodes", "Features", "IsDeleted", "Kind", "Name", "PriceInRupees", "PriceLabel", "SortOrder", "Tagline", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000501"), "FREE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, "[]", "[\"Basic profile\",\"Basic search\"]", false, "MembershipPlan", "Free", 0, "₹0", 1, "Explore", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000502"), "BASIC", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 90, "[\"ADVANCED_SEARCH\"]", "[\"Advanced search\",\"10 interests a day\"]", false, "MembershipPlan", "Basic", 1499, "₹1,499", 2, "Entry", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000503"), "PREMIUM", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 90, "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\"]", "[\"Chat\",\"Contact unlock\",\"More visibility\"]", false, "MembershipPlan", "Premium", 3999, "₹3,999", 3, "Serious matchmaking", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000504"), "ELITE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 180, "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\"]", "[\"Priority recommendations\",\"Profile boost\"]", false, "MembershipPlan", "Elite", 7999, "₹7,999", 4, "High-value matchmaking", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000505"), "LUXURY", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 180, "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\",\"MATCHMAKER_ASSISTANCE\"]", "[\"Matchmaker assistance\",\"Family coordination\"]", false, "MembershipPlan", "Luxury", 14999, "₹14,999", 5, "Concierge", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000506"), "ULTRA_LUXURY", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 365, "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\",\"MATCHMAKER_ASSISTANCE\",\"CONCIERGE_SERVICE\"]", "[\"Dedicated relationship manager\"]", false, "MembershipPlan", "Ultra Luxury", null, "On request", 6, "Private service", null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000507"), "BUREAU_SERVICE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 180, "[\"MATCHMAKER_ASSISTANCE\",\"ADVANCED_SEARCH\"]", "[\"Personal matchmaker\",\"Profile verification\",\"Database search on your behalf\"]", false, "BureauService", "Bureau Service", 9999, "₹9,999", 7, "Assisted matchmaking", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlanSubscriptions_OwnerUserId_Status",
                schema: "commerce",
                table: "PlanSubscriptions",
                columns: new[] { "OwnerUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Code",
                schema: "commerce",
                table: "SubscriptionPlans",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubscriptionPlans",
                schema: "commerce");

            migrationBuilder.DropIndex(
                name: "IX_PlanSubscriptions_OwnerUserId_Status",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "EndsOn",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "Kind",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "MatchmakerId",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "PlanCode",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "StartsOn",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.CreateIndex(
                name: "IX_PlanSubscriptions_Status",
                schema: "commerce",
                table: "PlanSubscriptions",
                column: "Status");
        }
    }
}
