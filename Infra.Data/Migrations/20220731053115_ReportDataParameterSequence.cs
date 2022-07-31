using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReportDataParameterSequence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.AlterColumn<long>(
                name: "SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<int>(
                name: "Sequence",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemicValueId",
                principalSchema: "dbo",
                principalTable: "SystemReportDataParameterSystemicValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.DropColumn(
                name: "Sequence",
                schema: "dbo",
                table: "SystemReportDataParameter");

            migrationBuilder.AlterColumn<long>(
                name: "SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportDataParameter_SystemReportDataParameterSystemicValue_SystemicValueId",
                schema: "dbo",
                table: "SystemReportDataParameter",
                column: "SystemicValueId",
                principalSchema: "dbo",
                principalTable: "SystemReportDataParameterSystemicValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
