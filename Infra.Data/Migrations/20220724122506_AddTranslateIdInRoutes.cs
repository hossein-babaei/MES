using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class AddTranslateIdInRoutes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRoutes_SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "SystemTranslateId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRoutes_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "SystemTranslateId",
                principalSchema: "dbo",
                principalTable: "SystemTranslate",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRoutes_SystemTranslate_SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRoutes_SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropColumn(
                name: "SystemTranslateId",
                schema: "dbo",
                table: "SystemSecurityRoutes");
        }
    }
}
