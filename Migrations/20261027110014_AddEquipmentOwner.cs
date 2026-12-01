using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentIt.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicationUserId",
                table: "Equipments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_ApplicationUserId",
                table: "Equipments",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_ApplicationUsers_ApplicationUserId",
                table: "Equipments",
                column: "ApplicationUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "ApplicationUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_ApplicationUsers_ApplicationUserId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_ApplicationUserId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Equipments");
        }
    }
}
