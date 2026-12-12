using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _MZ_Shop.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOrderRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AddUserId",
                table: "OrderInformations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OrderInformations_AddUserId",
                table: "OrderInformations",
                column: "AddUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderInformations_AddUsers_AddUserId",
                table: "OrderInformations",
                column: "AddUserId",
                principalTable: "AddUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderInformations_AddUsers_AddUserId",
                table: "OrderInformations");

            migrationBuilder.DropIndex(
                name: "IX_OrderInformations_AddUserId",
                table: "OrderInformations");

            migrationBuilder.DropColumn(
                name: "AddUserId",
                table: "OrderInformations");
        }
    }
}
