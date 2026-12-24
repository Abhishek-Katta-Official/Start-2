using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Matrimony.Member.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IndexMemberPlacement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_MemberAccounts_BranchId",
                schema: "member",
                table: "MemberAccounts",
                column: "BranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MemberAccounts_BranchId",
                schema: "member",
                table: "MemberAccounts");
        }
    }
}
