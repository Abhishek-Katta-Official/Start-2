using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Subscription.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanVersionsAndLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPlans_Code",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "FeatureCodes",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "PriceInRupees",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.CreateSequence(
                name: "SubscriptionNumbers",
                schema: "commerce");

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "PriceMinorUnits",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PublishedOn",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RetiredOn",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "TaxInclusive",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ActivatedOn",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CancelAtPeriodEnd",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CancelledOn",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DurationDays",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentOrderId",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlanVersion",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "PlanVersionId",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<long>(
                name: "PriceMinorUnits",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "SubscriberType",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SubscriptionNumber",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "TaxInclusive",
                schema: "commerce",
                table: "PlanSubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PlanEntitlements",
                schema: "commerce",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeatureCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Limit = table.Column<int>(type: "int", nullable: true),
                    ResetPeriod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("PK_PlanEntitlements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanEntitlements_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalSchema: "commerce",
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionOutboxMessages",
                schema: "commerce",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SubscriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PublishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    LastError = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_SubscriptionOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionStatusHistory",
                schema: "commerce",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubscriptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    ToStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
                    table.PrimaryKey("PK_SubscriptionStatusHistory", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "commerce",
                table: "PlanEntitlements",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "FeatureCode", "IsDeleted", "Limit", "ResetPeriod", "SubscriptionPlanId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000620"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000502"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000630"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000503"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000631"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CHAT_ENABLED", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000503"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000632"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CONTACT_UNLOCK", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000503"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000640"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000504"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000641"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CHAT_ENABLED", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000504"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000642"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CONTACT_UNLOCK", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000504"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000643"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PRIORITY_RECOMMENDATIONS", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000504"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000650"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000505"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000651"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CHAT_ENABLED", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000505"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000652"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CONTACT_UNLOCK", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000505"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000653"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PRIORITY_RECOMMENDATIONS", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000505"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000654"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "MATCHMAKER_ASSISTANCE", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000505"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000660"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000661"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CHAT_ENABLED", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000662"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CONTACT_UNLOCK", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000663"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PRIORITY_RECOMMENDATIONS", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000664"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "MATCHMAKER_ASSISTANCE", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000665"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "CONCIERGE_SERVICE", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000506"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000670"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "MATCHMAKER_ASSISTANCE", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000507"), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000671"), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "ADVANCED_SEARCH", false, null, "None", new Guid("0193a000-0000-7000-8000-000000000507"), null, null }
                });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000501"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 0L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000502"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 149900L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000503"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 399900L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000504"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 799900L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000505"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 1499900L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000506"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000507"),
                columns: new[] { "Currency", "PriceMinorUnits", "PublishedOn", "RetiredOn", "Status", "TaxInclusive", "Version" },
                values: new object[] { "INR", 999900L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Published", true, 1 });

            migrationBuilder.Sql(@"
UPDATE s SET
    s.[Status] = CASE s.[Status] WHEN 'Pending' THEN 'PendingPayment' WHEN 'Archived' THEN 'Cancelled' ELSE s.[Status] END,
    s.[CancellationReason] = CASE WHEN s.[Status] = 'Archived' THEN 'replaced_by_new_plan' ELSE s.[CancellationReason] END,
    s.[CancelledOn] = CASE WHEN s.[Status] = 'Archived' THEN COALESCE(s.[UpdatedOn], s.[CreatedOn]) ELSE s.[CancelledOn] END,
    s.[ActivatedOn] = CASE WHEN s.[Status] = 'Active' THEN s.[StartsOn] ELSE s.[ActivatedOn] END,
    s.[SubscriberType] = 'Member',
    s.[PlanVersionId] = p.[Id],
    s.[PlanVersion] = p.[Version],
    s.[PriceMinorUnits] = COALESCE(p.[PriceMinorUnits], 0),
    s.[Currency] = p.[Currency],
    s.[TaxInclusive] = p.[TaxInclusive],
    s.[DurationDays] = p.[DurationDays]
FROM [commerce].[PlanSubscriptions] s
JOIN [commerce].[SubscriptionPlans] p ON p.[Code] = s.[PlanCode];

UPDATE [commerce].[PlanSubscriptions]
SET [SubscriptionNumber] = CONCAT('SUB-', FORMAT(NEXT VALUE FOR [commerce].[SubscriptionNumbers], '000000'))
WHERE [SubscriptionNumber] = '';
");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Code_Published",
                schema: "commerce",
                table: "SubscriptionPlans",
                column: "Code",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] = 'Published'");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Code_Version",
                schema: "commerce",
                table: "SubscriptionPlans",
                columns: new[] { "Code", "Version" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PlanSubscriptions_Status_EndsOn",
                schema: "commerce",
                table: "PlanSubscriptions",
                columns: new[] { "Status", "EndsOn" });

            migrationBuilder.CreateIndex(
                name: "IX_PlanSubscriptions_SubscriptionNumber",
                schema: "commerce",
                table: "PlanSubscriptions",
                column: "SubscriptionNumber",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PlanEntitlements_SubscriptionPlanId_FeatureCode",
                schema: "commerce",
                table: "PlanEntitlements",
                columns: new[] { "SubscriptionPlanId", "FeatureCode" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionOutboxMessages_PublishedOn_OccurredOn",
                schema: "commerce",
                table: "SubscriptionOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionStatusHistory_SubscriptionId_ChangedOn",
                schema: "commerce",
                table: "SubscriptionStatusHistory",
                columns: new[] { "SubscriptionId", "ChangedOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanEntitlements",
                schema: "commerce");

            migrationBuilder.DropTable(
                name: "SubscriptionOutboxMessages",
                schema: "commerce");

            migrationBuilder.DropTable(
                name: "SubscriptionStatusHistory",
                schema: "commerce");

            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPlans_Code_Published",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPlans_Code_Version",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropIndex(
                name: "IX_PlanSubscriptions_Status_EndsOn",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_PlanSubscriptions_SubscriptionNumber",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "Currency",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "PriceMinorUnits",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "PublishedOn",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "RetiredOn",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "TaxInclusive",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "Version",
                schema: "commerce",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "ActivatedOn",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "CancelAtPeriodEnd",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "CancelledOn",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "Currency",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "DurationDays",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "PaymentOrderId",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "PlanVersion",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "PlanVersionId",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "PriceMinorUnits",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "SubscriberType",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "SubscriptionNumber",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropColumn(
                name: "TaxInclusive",
                schema: "commerce",
                table: "PlanSubscriptions");

            migrationBuilder.DropSequence(
                name: "SubscriptionNumbers",
                schema: "commerce");

            migrationBuilder.AddColumn<string>(
                name: "FeatureCodes",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PriceInRupees",
                schema: "commerce",
                table: "SubscriptionPlans",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000501"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[]", 0 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000502"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"ADVANCED_SEARCH\"]", 1499 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000503"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\"]", 3999 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000504"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\"]", 7999 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000505"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\",\"MATCHMAKER_ASSISTANCE\"]", 14999 });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000506"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"ADVANCED_SEARCH\",\"CHAT_ENABLED\",\"CONTACT_UNLOCK\",\"PRIORITY_RECOMMENDATIONS\",\"MATCHMAKER_ASSISTANCE\",\"CONCIERGE_SERVICE\"]", null });

            migrationBuilder.UpdateData(
                schema: "commerce",
                table: "SubscriptionPlans",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000507"),
                columns: new[] { "FeatureCodes", "PriceInRupees" },
                values: new object[] { "[\"MATCHMAKER_ASSISTANCE\",\"ADVANCED_SEARCH\"]", 9999 });

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Code",
                schema: "commerce",
                table: "SubscriptionPlans",
                column: "Code",
                unique: true);
        }
    }
}
