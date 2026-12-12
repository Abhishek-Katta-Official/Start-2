using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Chat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameMessageRemovedOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RemovedOn",
                schema: "communication",
                table: "ChatMessages",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.Sql("UPDATE [communication].[ChatMessages] SET [RemovedOn] = [DeletedOn], [DeletedOn] = NULL WHERE [Status] = 'Deleted' AND [IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [communication].[ChatMessages] SET [DeletedOn] = [RemovedOn] WHERE [RemovedOn] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.DropColumn(
                name: "RemovedOn",
                schema: "communication",
                table: "ChatMessages");
        }
    }
}
