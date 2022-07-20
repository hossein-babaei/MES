using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReportListParameterDetailFKfix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportListParameterDetail_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail");

            migrationBuilder.DropIndex(
                name: "IX_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail");

            migrationBuilder.DropColumn(
                name: "SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail");

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportListParameterDetail_ReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                column: "ReportListParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportListParameterDetail_SystemReportListParameter_ReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                column: "ReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportListParameterDetail_SystemReportListParameter_ReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail");

            migrationBuilder.DropIndex(
                name: "IX_SystemReportListParameterDetail_ReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail");

            migrationBuilder.AddColumn<long>(
                name: "SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportListParameterDetail_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                column: "SystemReportListParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportListParameterDetail_SystemReportListParameter_SystemReportListParameterId",
                schema: "dbo",
                table: "SystemReportListParameterDetail",
                column: "SystemReportListParameterId",
                principalSchema: "dbo",
                principalTable: "SystemReportListParameter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
