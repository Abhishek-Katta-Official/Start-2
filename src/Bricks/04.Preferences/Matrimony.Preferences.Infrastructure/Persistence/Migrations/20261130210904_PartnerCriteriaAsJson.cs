using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Preferences.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PartnerCriteriaAsJson : Migration
    {
        private static readonly string[] ListColumns = ["Religions", "MotherTongues", "Cities", "Educations", "MaritalStatuses"];

        private static readonly string[] RangeColumns = ["MinAge", "MaxAge", "MinHeightCm", "MaxHeightCm"];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Criteria",
                schema: "preference",
                table: "PartnerPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.Sql("""
                UPDATE [preference].[PartnerPreferences]
                SET [Criteria] = JSON_OBJECT(
                    'MinAge': [MinAge],
                    'MaxAge': [MaxAge],
                    'MinHeightCm': [MinHeightCm],
                    'MaxHeightCm': [MaxHeightCm],
                    'Religions': JSON_QUERY([Religions]),
                    'MotherTongues': JSON_QUERY([MotherTongues]),
                    'Cities': JSON_QUERY([Cities]),
                    'Educations': JSON_QUERY([Educations]),
                    'MaritalStatuses': JSON_QUERY([MaritalStatuses])
                    NULL ON NULL)
                """);

            foreach (var column in RangeColumns)
            {
                migrationBuilder.DropColumn(name: column, schema: "preference", table: "PartnerPreferences");
            }

            foreach (var column in ListColumns)
            {
                migrationBuilder.DropColumn(name: column, schema: "preference", table: "PartnerPreferences");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var column in RangeColumns)
            {
                migrationBuilder.AddColumn<int>(name: column, schema: "preference", table: "PartnerPreferences", type: "int", nullable: true);
            }

            foreach (var column in ListColumns)
            {
                migrationBuilder.AddColumn<string>(name: column, schema: "preference", table: "PartnerPreferences", type: "nvarchar(max)", nullable: false, defaultValue: "[]");
            }

            migrationBuilder.Sql("""
                UPDATE [preference].[PartnerPreferences]
                SET [MinAge] = JSON_VALUE([Criteria], '$.MinAge'),
                    [MaxAge] = JSON_VALUE([Criteria], '$.MaxAge'),
                    [MinHeightCm] = JSON_VALUE([Criteria], '$.MinHeightCm'),
                    [MaxHeightCm] = JSON_VALUE([Criteria], '$.MaxHeightCm'),
                    [Religions] = ISNULL(JSON_QUERY([Criteria], '$.Religions'), '[]'),
                    [MotherTongues] = ISNULL(JSON_QUERY([Criteria], '$.MotherTongues'), '[]'),
                    [Cities] = ISNULL(JSON_QUERY([Criteria], '$.Cities'), '[]'),
                    [Educations] = ISNULL(JSON_QUERY([Criteria], '$.Educations'), '[]'),
                    [MaritalStatuses] = ISNULL(JSON_QUERY([Criteria], '$.MaritalStatuses'), '[]')
                """);

            migrationBuilder.DropColumn(name: "Criteria", schema: "preference", table: "PartnerPreferences");
        }
    }
}
