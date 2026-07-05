using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MES.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionRunNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RunNo",
                table: "ProductionRuns",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "ProductionRuns"
                SET "RunNo" = 'RUN-' || upper(left(replace("Id"::text, '-', ''), 12));
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRuns_RunNo",
                table: "ProductionRuns",
                column: "RunNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductionRuns_RunNo",
                table: "ProductionRuns");

            migrationBuilder.DropColumn(
                name: "RunNo",
                table: "ProductionRuns");
        }
    }
}
