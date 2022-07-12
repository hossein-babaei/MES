using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReportListParameterUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter",
                column: "SystemReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportParameter_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportParameter",
                column: "SystemReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameterDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
