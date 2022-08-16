using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ManualColumnArrangeForReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Column",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Row",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaximumParameterDisplayColumn",
                schema: "dbo",
                table: "SystemReport",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LevelNumber",
                schema: "dbo",
                table: "SystemFunctionModel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sequence",
                schema: "dbo",
                table: "SystemFunctionModel",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Column",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "Row",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "MaximumParameterDisplayColumn",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.DropColumn(
                name: "LevelNumber",
                schema: "dbo",
                table: "SystemFunctionModel");

            migrationBuilder.DropColumn(
                name: "Sequence",
                schema: "dbo",
                table: "SystemFunctionModel");
        }
    }
}
