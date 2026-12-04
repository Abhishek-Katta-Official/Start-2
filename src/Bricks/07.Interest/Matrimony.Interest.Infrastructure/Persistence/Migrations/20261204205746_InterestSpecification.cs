using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Interest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InterestSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_SenderUserId_ReceiverUserId_Status",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.CreateSequence(
                name: "InterestNumbers",
                schema: "engagement");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosedOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureReason",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConnectionId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ExpiryReminderSentOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InformationRequestCount",
                schema: "engagement",
                table: "InterestRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "InterestNumber",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastRemindedOn",
                schema: "engagement",
                table: "InterestRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PolicyVersion",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReminderCount",
                schema: "engagement",
                table: "InterestRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "SenderBranchId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SenderTenantId",
                schema: "engagement",
                table: "InterestRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StatusBeforeReview",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InterestAudits",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConnectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorMemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_InterestAudits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InterestConnections",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberAUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberBUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    EstablishedByInterestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstablishedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ClosedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ClosedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClosureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_InterestConnections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InterestMessages",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MessageType = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    SenderUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    SentOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModerationStatus = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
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
                    table.PrimaryKey("PK_InterestMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterestMessages_InterestRequests_InterestRequestId",
                        column: x => x.InterestRequestId,
                        principalSchema: "engagement",
                        principalTable: "InterestRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InterestOutboxMessages",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConnectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_InterestOutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InterestPolicies",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    ScopeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EffectiveFrom = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EffectiveTo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PublishedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Settings_AllowBulkInterest = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowInformationRequest = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowIntroductoryMessage = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowReinterestAfterDecline = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowReinterestAfterExpiry = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowReinterestAfterWithdrawal = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowReminders = table.Column<bool>(type: "bit", nullable: false),
                    Settings_AllowSendInterest = table.Column<bool>(type: "bit", nullable: false),
                    Settings_ExpirationDays = table.Column<int>(type: "int", nullable: false),
                    Settings_FreeDailyRequests = table.Column<int>(type: "int", nullable: false),
                    Settings_IntroductoryMessageRequired = table.Column<bool>(type: "bit", nullable: false),
                    Settings_MaximumInformationRequests = table.Column<int>(type: "int", nullable: false),
                    Settings_MaximumMessageLength = table.Column<int>(type: "int", nullable: false),
                    Settings_MaximumPendingIncoming = table.Column<int>(type: "int", nullable: false),
                    Settings_MaximumPendingOutgoing = table.Column<int>(type: "int", nullable: false),
                    Settings_MaximumRemindersPerRequest = table.Column<int>(type: "int", nullable: false),
                    Settings_PaidDailyRequests = table.Column<int>(type: "int", nullable: false),
                    Settings_ReinterestCooldownDays = table.Column<int>(type: "int", nullable: false),
                    Settings_ReminderDaysBeforeExpiry = table.Column<int>(type: "int", nullable: false),
                    Settings_RequireMatchmakerApproval = table.Column<bool>(type: "bit", nullable: false),
                    Settings_RequireSubscription = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_InterestPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InterestReminders",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReminderType = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    ScheduledOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SentOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_InterestReminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterestReminders_InterestRequests_InterestRequestId",
                        column: x => x.InterestRequestId,
                        principalSchema: "engagement",
                        principalTable: "InterestRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InterestResponses",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReplyType = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReasonCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    RespondedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RespondedForUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RespondedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsCurrent = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_InterestResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterestResponses_InterestRequests_InterestRequestId",
                        column: x => x.InterestRequestId,
                        principalSchema: "engagement",
                        principalTable: "InterestRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InterestStatusHistory",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterestRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStatus = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChangedForUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Source = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChangedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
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
                    table.PrimaryKey("PK_InterestStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterestStatusHistory_InterestRequests_InterestRequestId",
                        column: x => x.InterestRequestId,
                        principalSchema: "engagement",
                        principalTable: "InterestRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [Status] = N'Pending' WHERE [Status] = N'Sent';");
            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [Source] = CASE WHEN [SentByUserId] = [SenderUserId] THEN N'Self' ELSE N'Matchmaker' END, [PolicyVersion] = N'legacy';");
            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [InterestNumber] = N'INT-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR [engagement].[InterestNumbers] AS nvarchar(20)), 6);");
            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [ClosedOn] = COALESCE([RespondedOn], [UpdatedOn], [SentOn]) WHERE [Status] IN (N'Declined', N'Withdrawn', N'Expired');");
            migrationBuilder.Sql(@"INSERT INTO [engagement].[InterestPolicies] ([Id], [Scope], [ScopeId], [Status], [Version], [Notes], [EffectiveFrom], [Settings_AllowBulkInterest], [Settings_AllowInformationRequest], [Settings_AllowIntroductoryMessage], [Settings_AllowReinterestAfterDecline], [Settings_AllowReinterestAfterExpiry], [Settings_AllowReinterestAfterWithdrawal], [Settings_AllowReminders], [Settings_AllowSendInterest], [Settings_ExpirationDays], [Settings_FreeDailyRequests], [Settings_IntroductoryMessageRequired], [Settings_MaximumInformationRequests], [Settings_MaximumMessageLength], [Settings_MaximumPendingIncoming], [Settings_MaximumPendingOutgoing], [Settings_MaximumRemindersPerRequest], [Settings_PaidDailyRequests], [Settings_ReinterestCooldownDays], [Settings_ReminderDaysBeforeExpiry], [Settings_RequireMatchmakerApproval], [Settings_RequireSubscription], [CreatedOn], [CreatedBy], [IsDeleted])
SELECT TOP (1) NEWID(), N'Platform', NULL, N'Published', 1, N'Migrated from engagement settings', SYSDATETIMEOFFSET(), 0, 1, 1, 0, 1, 1, 1, 1,
    CASE WHEN [InterestExpiryDays] < 4 THEN 4 WHEN [InterestExpiryDays] > 90 THEN 90 ELSE [InterestExpiryDays] END,
    CASE WHEN [FreeDailyInterestLimit] < 0 THEN 0 WHEN [FreeDailyInterestLimit] > 100 THEN 100 ELSE [FreeDailyInterestLimit] END,
    0, 2, 500, 200, 20, 1,
    CASE WHEN [PaidDailyInterestLimit] < 0 THEN 0 WHEN [PaidDailyInterestLimit] > 100 THEN 100 ELSE [PaidDailyInterestLimit] END,
    CASE WHEN [CoolingOffDays] < 0 THEN 0 WHEN [CoolingOffDays] > 365 THEN 365 ELSE [CoolingOffDays] END,
    3, 0, 0, SYSDATETIMEOFFSET(), N'migration', 0
FROM [engagement].[EngagementSettings]
WHERE [IsDeleted] = 0
ORDER BY COALESCE([UpdatedOn], [CreatedOn]) DESC;");

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_InterestNumber",
                schema: "engagement",
                table: "InterestRequests",
                column: "InterestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_ReceiverUserId_Status_SentOn",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "ReceiverUserId", "Status", "SentOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_SenderUserId_IdempotencyKey",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "SenderUserId", "IdempotencyKey" },
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InterestRequests_SenderUserId_Status_SentOn",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "SenderUserId", "Status", "SentOn" });

            migrationBuilder.CreateIndex(
                name: "UX_InterestRequests_OpenPerDirection",
                schema: "engagement",
                table: "InterestRequests",
                columns: new[] { "SenderUserId", "ReceiverUserId" },
                unique: true,
                filter: "[Status] IN ('Pending', 'InformationRequested', 'ResponseReceived', 'UnderReview') AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_InterestAudits_InterestRequestId_OccurredOn",
                schema: "engagement",
                table: "InterestAudits",
                columns: new[] { "InterestRequestId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestAudits_OccurredOn",
                schema: "engagement",
                table: "InterestAudits",
                column: "OccurredOn");

            migrationBuilder.CreateIndex(
                name: "IX_InterestConnections_MemberBUserId_Status",
                schema: "engagement",
                table: "InterestConnections",
                columns: new[] { "MemberBUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_InterestConnections_OpenPair",
                schema: "engagement",
                table: "InterestConnections",
                columns: new[] { "MemberAUserId", "MemberBUserId" },
                unique: true,
                filter: "[Status] IN ('Active', 'Paused') AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_InterestMessages_InterestRequestId_SentOn",
                schema: "engagement",
                table: "InterestMessages",
                columns: new[] { "InterestRequestId", "SentOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestOutboxMessages_PublishedOn_OccurredOn",
                schema: "engagement",
                table: "InterestOutboxMessages",
                columns: new[] { "PublishedOn", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestPolicies_Scope_ScopeId_Status",
                schema: "engagement",
                table: "InterestPolicies",
                columns: new[] { "Scope", "ScopeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestPolicies_Scope_ScopeId_Version",
                schema: "engagement",
                table: "InterestPolicies",
                columns: new[] { "Scope", "ScopeId", "Version" },
                unique: true,
                filter: "[ScopeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InterestReminders_InterestRequestId_ReminderType",
                schema: "engagement",
                table: "InterestReminders",
                columns: new[] { "InterestRequestId", "ReminderType" },
                unique: true,
                filter: "[ReminderType] = 'BeforeExpiry'");

            migrationBuilder.CreateIndex(
                name: "IX_InterestReminders_Status_ScheduledOn",
                schema: "engagement",
                table: "InterestReminders",
                columns: new[] { "Status", "ScheduledOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestResponses_InterestRequestId_RespondedOn",
                schema: "engagement",
                table: "InterestResponses",
                columns: new[] { "InterestRequestId", "RespondedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InterestStatusHistory_InterestRequestId_ChangedOn",
                schema: "engagement",
                table: "InterestStatusHistory",
                columns: new[] { "InterestRequestId", "ChangedOn" });

            migrationBuilder.DropTable(
                name: "EngagementSettings",
                schema: "engagement");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [Status] = N'Sent' WHERE [Status] IN (N'Pending', N'InformationRequested', N'ResponseReceived', N'UnderReview');");
            migrationBuilder.Sql("UPDATE [engagement].[InterestRequests] SET [Status] = N'Withdrawn' WHERE [Status] IN (N'Cancelled', N'Blocked');");

            migrationBuilder.DropTable(
                name: "InterestAudits",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestConnections",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestMessages",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestOutboxMessages",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestPolicies",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestReminders",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestResponses",
                schema: "engagement");

            migrationBuilder.DropTable(
                name: "InterestStatusHistory",
                schema: "engagement");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_InterestNumber",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_ReceiverUserId_Status_SentOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_SenderUserId_IdempotencyKey",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "IX_InterestRequests_SenderUserId_Status_SentOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropIndex(
                name: "UX_InterestRequests_OpenPerDirection",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ClosureReason",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ConnectionId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ExpiryReminderSentOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "InformationRequestCount",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "InterestNumber",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "LastRemindedOn",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "PolicyVersion",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "ReminderCount",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "SenderBranchId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "SenderTenantId",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "Source",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropColumn(
                name: "StatusBeforeReview",
                schema: "engagement",
                table: "InterestRequests");

            migrationBuilder.DropSequence(
                name: "InterestNumbers",
                schema: "engagement");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(24)",
                oldMaxLength: 24);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                schema: "engagement",
                table: "InterestRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "EngagementSettings",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoolingOffDays = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    DeletedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    FreeDailyInterestLimit = table.Column<int>(type: "int", nullable: false),
                    InterestExpiryDays = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    PaidDailyInterestLimit = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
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
        }
    }
}
