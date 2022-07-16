using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReportDataParameterFilterColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FilterColumn",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FilterOperator",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilterColumn",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "FilterOperator",
                schema: "dbo",
                table: "SystemReportDataParameter");
        }
    }
}
