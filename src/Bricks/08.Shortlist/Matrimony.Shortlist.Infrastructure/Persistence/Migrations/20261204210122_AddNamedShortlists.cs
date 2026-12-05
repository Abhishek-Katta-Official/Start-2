using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Shortlist.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNamedShortlists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxShortlists",
                schema: "engagement",
                table: "ShortlistSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewStatus",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ShortlistId",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Source",
                schema: "engagement",
                table: "ShortlistEntries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "MemberShortlists",
                schema: "engagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastActivityOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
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
                    table.PrimaryKey("PK_MemberShortlists", x => x.Id);
                });

            migrationBuilder.Sql("""
                INSERT INTO [engagement].[MemberShortlists] ([Id], [OwnerUserId], [Name], [IsDefault], [Status], [DisplayOrder], [CreatedByUserId], [LastActivityOn], [CreatedOn], [IsDeleted])
                SELECT NEWID(), [OwnerUserId], N'My Shortlist', 1, N'Active', 0, [OwnerUserId], SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET(), 0
                FROM (SELECT DISTINCT [OwnerUserId] FROM [engagement].[ShortlistEntries]) AS [Owners];

                UPDATE [Entries]
                SET [ShortlistId] = [Lists].[Id],
                    [Source] = CASE WHEN [Entries].[Source] = N'' THEN N'Manual' ELSE [Entries].[Source] END,
                    [Priority] = CASE WHEN [Entries].[Priority] = N'' THEN N'Normal' ELSE [Entries].[Priority] END,
                    [ReviewStatus] = CASE WHEN [Entries].[ReviewStatus] = N'' THEN N'Saved' ELSE [Entries].[ReviewStatus] END
                FROM [engagement].[ShortlistEntries] AS [Entries]
                INNER JOIN [engagement].[MemberShortlists] AS [Lists] ON [Lists].[OwnerUserId] = [Entries].[OwnerUserId] AND [Lists].[IsDefault] = 1;

                UPDATE [engagement].[ShortlistSettings] SET [MaxShortlists] = 10 WHERE [MaxShortlists] = 0;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistEntries_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                column: "CandidateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistEntries_ShortlistId_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries",
                columns: new[] { "ShortlistId", "CandidateUserId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ShortlistEntries_ShortlistId_DisplayOrder",
                schema: "engagement",
                table: "ShortlistEntries",
                columns: new[] { "ShortlistId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_MemberShortlists_OwnerUserId",
                schema: "engagement",
                table: "MemberShortlists",
                column: "OwnerUserId",
                unique: true,
                filter: "[IsDefault] = 1 AND [IsDeleted] = 0 AND [Status] = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_MemberShortlists_OwnerUserId_Status",
                schema: "engagement",
                table: "MemberShortlists",
                columns: new[] { "OwnerUserId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_ShortlistEntries_MemberShortlists_ShortlistId",
                schema: "engagement",
                table: "ShortlistEntries",
                column: "ShortlistId",
                principalSchema: "engagement",
                principalTable: "MemberShortlists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShortlistEntries_MemberShortlists_ShortlistId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropTable(
                name: "MemberShortlists",
                schema: "engagement");

            migrationBuilder.DropIndex(
                name: "IX_ShortlistEntries_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropIndex(
                name: "IX_ShortlistEntries_ShortlistId_CandidateUserId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropIndex(
                name: "IX_ShortlistEntries_ShortlistId_DisplayOrder",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "MaxShortlists",
                schema: "engagement",
                table: "ShortlistSettings");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "Priority",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "ReviewStatus",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "ShortlistId",
                schema: "engagement",
                table: "ShortlistEntries");

            migrationBuilder.DropColumn(
                name: "Source",
                schema: "engagement",
                table: "ShortlistEntries");
        }
    }
}
