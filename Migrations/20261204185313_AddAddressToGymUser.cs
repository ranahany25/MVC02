using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC02.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressToGymUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_BuldingNumber",
                table: "Trainers",
                newName: "Address_BuildingNumber");

            migrationBuilder.RenameColumn(
                name: "Address_BuldingNumber",
                table: "Members",
                newName: "Address_BuildingNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_BuildingNumber",
                table: "Trainers",
                newName: "Address_BuldingNumber");

            migrationBuilder.RenameColumn(
                name: "Address_BuildingNumber",
                table: "Members",
                newName: "Address_BuldingNumber");
        }
    }
}
