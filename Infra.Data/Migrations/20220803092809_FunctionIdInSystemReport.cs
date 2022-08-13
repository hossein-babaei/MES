using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class FunctionIdInSystemReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemReport",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_SystemReport_SystemFunctionId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemFunctionId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemReport_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemReport",
                column: "SystemFunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemReport_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.DropIndex(
                name: "IX_SystemReport_SystemFunctionId",
                schema: "dbo",
                table: "SystemReport");

            migrationBuilder.DropColumn(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemReport");
        }
    }
}
