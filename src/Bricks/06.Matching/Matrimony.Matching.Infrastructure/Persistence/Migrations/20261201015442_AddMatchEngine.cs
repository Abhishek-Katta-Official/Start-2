using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Matching.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MatchOverrides",
                schema: "matching",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CandidateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MatchmakerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_MatchOverrides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchRecommendations",
                schema: "matching",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MemberUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CandidateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecommendedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    MaxScore = table.Column<int>(type: "int", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    MatchmakerNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MatchedCriteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MissedCriteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_MatchRecommendations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchScoringSettings",
                schema: "matching",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsHoroscopeEnabled = table.Column<bool>(type: "bit", nullable: false),
                    DailyRecommendationLimit = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    AgeWeight = table.Column<int>(type: "int", nullable: false),
                    CareerWeight = table.Column<int>(type: "int", nullable: false),
                    EducationWeight = table.Column<int>(type: "int", nullable: false),
                    FamilyWeight = table.Column<int>(type: "int", nullable: false),
                    HoroscopeWeight = table.Column<int>(type: "int", nullable: false),
                    IncomeWeight = table.Column<int>(type: "int", nullable: false),
                    LifestyleWeight = table.Column<int>(type: "int", nullable: false),
                    LocationWeight = table.Column<int>(type: "int", nullable: false),
                    PreferencesWeight = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MatchScoringSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MatchOverrides_MemberUserId_CandidateUserId",
                schema: "matching",
                table: "MatchOverrides",
                columns: new[] { "MemberUserId", "CandidateUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchRecommendations_MemberUserId_CandidateUserId",
                schema: "matching",
                table: "MatchRecommendations",
                columns: new[] { "MemberUserId", "CandidateUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchRecommendations_MemberUserId_RecommendedOn",
                schema: "matching",
                table: "MatchRecommendations",
                columns: new[] { "MemberUserId", "RecommendedOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchOverrides",
                schema: "matching");

            migrationBuilder.DropTable(
                name: "MatchRecommendations",
                schema: "matching");

            migrationBuilder.DropTable(
                name: "MatchScoringSettings",
                schema: "matching");
        }
    }
}
