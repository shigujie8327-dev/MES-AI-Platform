using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionLineManagementFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "ProductionLines",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IntervalMode",
                table: "ProductionLines",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LineGroup",
                table: "ProductionLines",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LineType",
                table: "ProductionLines",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProcessType",
                table: "ProductionLines",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ShortName",
                table: "ProductionLines",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "ProductionLines");

            migrationBuilder.DropColumn(
                name: "IntervalMode",
                table: "ProductionLines");

            migrationBuilder.DropColumn(
                name: "LineGroup",
                table: "ProductionLines");

            migrationBuilder.DropColumn(
                name: "LineType",
                table: "ProductionLines");

            migrationBuilder.DropColumn(
                name: "ProcessType",
                table: "ProductionLines");

            migrationBuilder.DropColumn(
                name: "ShortName",
                table: "ProductionLines");
        }
    }
}
