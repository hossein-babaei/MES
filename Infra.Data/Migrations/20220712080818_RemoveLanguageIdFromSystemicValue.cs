using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class RemoveLanguageIdFromSystemicValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReportDataParameterSystemicValue_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue");

            migrationBuilder.DropIndex(
                name: "IX_SystemReportDataParameterSystemicValue_LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue");

            migrationBuilder.DropColumn(
                name: "LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_SystemReportDataParameterSystemicValue_LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReportDataParameterSystemicValue_SystemLanguage_LanguageId",
                schema: "dbo",
                table: "SystemReportDataParameterSystemicValue",
                column: "LanguageId",
                principalSchema: "dbo",
                principalTable: "SystemLanguage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
