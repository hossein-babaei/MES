using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SetSystemModelCascadeDelete : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelProperties_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelSearchDefaults");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemUser_UserId",
                schema: "dbo",
                table: "SystemModelSearchDefaults");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelProperties_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "SystemModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "SystemModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemUser_UserId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelProperties_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelSearchDefaults");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemUser_UserId",
                schema: "dbo",
                table: "SystemModelSearchDefaults");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelProperties_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "SystemModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemModel_SystemModelId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "SystemModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemModelSearchDefaults_SystemUser_UserId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");
        }
    }
}
