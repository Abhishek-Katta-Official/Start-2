using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Branch.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosedOn",
                schema: "tenant",
                table: "BureauBranches",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kind",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "OpenedOn",
                schema: "tenant",
                table: "BureauBranches",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Revision",
                schema: "tenant",
                table: "BureauBranches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TimeZoneId",
                schema: "tenant",
                table: "BureauBranches",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "BranchClosedDates",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_BranchClosedDates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BranchClosedDates_BureauBranches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "tenant",
                        principalTable: "BureauBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BranchHistoryEntries",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
                    table.PrimaryKey("PK_BranchHistoryEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BranchOpeningPeriods",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Day = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OpensAt = table.Column<TimeOnly>(type: "time", nullable: false),
                    ClosesAt = table.Column<TimeOnly>(type: "time", nullable: false),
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
                    table.PrimaryKey("PK_BranchOpeningPeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BranchOpeningPeriods_BureauBranches_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "tenant",
                        principalTable: "BureauBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BranchOutboxMessages",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_BranchOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BranchTransfers",
                schema: "tenant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ToBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RequestedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DecidedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DecidedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DecisionNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CompletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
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
                    table.PrimaryKey("PK_BranchTransfers", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "tenant",
                table: "BranchOpeningPeriods",
                columns: new[] { "Id", "BranchId", "ClosesAt", "CreatedBy", "CreatedOn", "Day", "DeletedBy", "DeletedOn", "IsDeleted", "OpensAt", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0193a000-0000-7000-8000-000000000501"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Monday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000502"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000503"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Wednesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000504"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thursday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000505"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Friday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000506"), new Guid("0193a000-0000-7000-8000-000000000301"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Saturday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000511"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Monday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000512"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000513"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Wednesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000514"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thursday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000515"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Friday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000516"), new Guid("0193a000-0000-7000-8000-000000000302"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Saturday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000521"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Monday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000522"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000523"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Wednesday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000524"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thursday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000525"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Friday", null, null, false, new TimeOnly(10, 0, 0), null, null },
                    { new Guid("0193a000-0000-7000-8000-000000000526"), new Guid("0193a000-0000-7000-8000-000000000303"), new TimeOnly(18, 30, 0), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Saturday", null, null, false, new TimeOnly(10, 0, 0), null, null }
                });

            migrationBuilder.UpdateData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000301"),
                columns: new[] { "ClosedOn", "Code", "Email", "Kind", "OpenedOn", "Revision", "TimeZoneId" },
                values: new object[] { null, "HYD", null, "HeadOffice", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "Asia/Kolkata" });

            migrationBuilder.UpdateData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000302"),
                columns: new[] { "ClosedOn", "Code", "Email", "Kind", "OpenedOn", "Revision", "TimeZoneId" },
                values: new object[] { null, "KNR", null, "Local", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "Asia/Kolkata" });

            migrationBuilder.UpdateData(
                schema: "tenant",
                table: "BureauBranches",
                keyColumn: "Id",
                keyValue: new Guid("0193a000-0000-7000-8000-000000000303"),
                columns: new[] { "ClosedOn", "Code", "Email", "Kind", "OpenedOn", "Revision", "TimeZoneId" },
                values: new object[] { null, "BLR", null, "Local", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "Asia/Kolkata" });

            migrationBuilder.Sql("""
                EXEC(N'
                UPDATE tenant.BureauBranches SET Status = ''Draft'' WHERE Status = ''Pending'';
                UPDATE tenant.BureauBranches SET Status = ''Closed'', ClosedOn = COALESCE(UpdatedOn, CreatedOn) WHERE Status = ''Archived'';
                WITH earlier AS (
                    SELECT Code, Kind, TimeZoneId, OpenedOn, Revision, Status, CreatedOn,
                        ROW_NUMBER() OVER (PARTITION BY TenantId ORDER BY CreatedOn, Id) AS Position,
                        ROW_NUMBER() OVER (PARTITION BY TenantId, Status, IsDeleted ORDER BY CreatedOn, Id) AS PositionInStatus,
                        (SELECT COUNT(*) FROM tenant.BureauBranches AS known WHERE known.TenantId = branch.TenantId AND known.Kind = ''HeadOffice'') AS HeadOfficeCount
                    FROM tenant.BureauBranches AS branch
                    WHERE Code = ''''
                )
                UPDATE earlier SET
                    Code = CONCAT(''B'', RIGHT(CONCAT(''000'', Position), 4)),
                    Kind = CASE WHEN Status = ''Active'' AND PositionInStatus = 1 AND HeadOfficeCount = 0 THEN ''HeadOffice'' ELSE ''Local'' END,
                    TimeZoneId = ''Asia/Kolkata'',
                    OpenedOn = CASE WHEN Status = ''Active'' THEN CreatedOn END,
                    Revision = 1;
                ');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_BureauBranches_ActiveHeadOffice",
                schema: "tenant",
                table: "BureauBranches",
                column: "TenantId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Kind] = 'HeadOffice' AND [Status] = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_BureauBranches_TenantId_Code",
                schema: "tenant",
                table: "BureauBranches",
                columns: new[] { "TenantId", "Code" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BranchClosedDates_BranchId_Date",
                schema: "tenant",
                table: "BranchClosedDates",
                columns: new[] { "BranchId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchHistoryEntries_BranchId_OccurredOn",
                schema: "tenant",
                table: "BranchHistoryEntries",
                columns: new[] { "BranchId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchOpeningPeriods_BranchId",
                schema: "tenant",
                table: "BranchOpeningPeriods",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchOutboxMessages_PublishedOn_OccurredOn",
                schema: "tenant",
                table: "BranchOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_FromBranchId_Status",
                schema: "tenant",
                table: "BranchTransfers",
                columns: new[] { "FromBranchId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_MemberUserId_RequestedOn",
                schema: "tenant",
                table: "BranchTransfers",
                columns: new[] { "MemberUserId", "RequestedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_Status_ExpiresOn",
                schema: "tenant",
                table: "BranchTransfers",
                columns: new[] { "Status", "ExpiresOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_TenantId_RequestedOn",
                schema: "tenant",
                table: "BranchTransfers",
                columns: new[] { "TenantId", "RequestedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_ToBranchId_Status",
                schema: "tenant",
                table: "BranchTransfers",
                columns: new[] { "ToBranchId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchTransfers_UnfinishedMember",
                schema: "tenant",
                table: "BranchTransfers",
                column: "MemberUserId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [Status] IN ('Requested', 'Accepted')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchClosedDates",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "BranchHistoryEntries",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "BranchOpeningPeriods",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "BranchOutboxMessages",
                schema: "tenant");

            migrationBuilder.DropTable(
                name: "BranchTransfers",
                schema: "tenant");

            migrationBuilder.DropIndex(
                name: "IX_BureauBranches_ActiveHeadOffice",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropIndex(
                name: "IX_BureauBranches_TenantId_Code",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "Kind",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "OpenedOn",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "Revision",
                schema: "tenant",
                table: "BureauBranches");

            migrationBuilder.DropColumn(
                name: "TimeZoneId",
                schema: "tenant",
                table: "BureauBranches");
        }
    }
}
