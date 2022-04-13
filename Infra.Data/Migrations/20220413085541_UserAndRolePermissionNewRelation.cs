using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class UserAndRolePermissionNewRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModelPropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModelPropertyId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModel_ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModelProperties_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModelPropertyId",
                principalSchema: "dbo",
                principalTable: "SystemModelProperties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModel_ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModelId",
                principalSchema: "dbo",
                principalTable: "SystemModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModelProperties_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModelPropertyId",
                principalSchema: "dbo",
                principalTable: "SystemModelProperties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModel_ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModelProperties_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModel_ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModelProperties_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "ModelId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "ModelId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "ModelPropertyId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");
        }
    }
}
