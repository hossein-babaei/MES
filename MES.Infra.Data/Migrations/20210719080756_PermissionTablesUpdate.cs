using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class PermissionTablesUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSecurityRolePermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ParentId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityRolePermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSecurityUserPermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ParentId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityUserPermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSecurityRolePermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSecurityUserPermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_ParentId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");
        }
    }
}
