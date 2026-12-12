using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _MZ_Shop.Migrations
{
    /// <inheritdoc />
    public partial class RenameNameToFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "OrderInformations",
                newName: "FullName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "OrderInformations",
                newName: "Name");
        }
    }
}
