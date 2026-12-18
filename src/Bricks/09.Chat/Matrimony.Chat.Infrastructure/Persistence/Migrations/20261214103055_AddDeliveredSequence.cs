using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Chat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveredSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastDeliveredOn",
                schema: "communication",
                table: "ConversationPreferences",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastDeliveredSequence",
                schema: "communication",
                table: "ConversationPreferences",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Sequence",
                schema: "communication",
                table: "ChatOutboxMessages",
                type: "bigint",
                nullable: true);

            migrationBuilder.Sql("UPDATE [communication].[ConversationPreferences] SET [LastDeliveredSequence] = [LastReadSequence], [LastDeliveredOn] = [LastReadOn] WHERE [LastReadSequence] > 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastDeliveredOn",
                schema: "communication",
                table: "ConversationPreferences");

            migrationBuilder.DropColumn(
                name: "LastDeliveredSequence",
                schema: "communication",
                table: "ConversationPreferences");

            migrationBuilder.DropColumn(
                name: "Sequence",
                schema: "communication",
                table: "ChatOutboxMessages");
        }
    }
}
