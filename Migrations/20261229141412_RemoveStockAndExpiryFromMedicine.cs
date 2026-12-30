using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Al_shifa_pharmacy.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStockAndExpiryFromMedicine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "Stock",
                table: "Medicines");

            migrationBuilder.RenameColumn(
                name: "Requiresprescription",
                table: "Medicines",
                newName: "RequiresPrescription");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RequiresPrescription",
                table: "Medicines",
                newName: "Requiresprescription");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ExpiryDate",
                table: "Medicines",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "Medicines",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
