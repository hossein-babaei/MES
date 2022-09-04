using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemReportUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReport_SystemReportQueryData_SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.AlterColumn<long>(
                name: "SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "StoredProcedureName",
                schema: "dbo",
                table: "SystemReport",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReport_SystemReportQueryData_SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemReportQueryDataId",
                principalSchema: "dbo",
                principalTable: "SystemReportQueryData",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReport_SystemReportQueryData_SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.DropColumn(
                name: "StoredProcedureName",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.AlterColumn<long>(
                name: "SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReport_SystemReportQueryData_SystemReportQueryDataId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemReportQueryDataId",
                principalSchema: "dbo",
                principalTable: "SystemReportQueryData",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
