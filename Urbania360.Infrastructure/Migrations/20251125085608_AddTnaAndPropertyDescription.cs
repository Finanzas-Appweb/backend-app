using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Urbania360.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTnaAndPropertyDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Properties",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AnnualRateTna",
                table: "Banks",
                type: "decimal(6,4)",
                precision: 6,
                scale: 4,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "AnnualRateTna",
                table: "Banks");
        }
    }
}
