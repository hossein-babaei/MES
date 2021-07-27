using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class PermissionTablesEdited : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModule_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemRole_ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModule_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemUser_ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.AlterColumn<string>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_UserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_RoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SubModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModule_ModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ModuleId",
                principalSchema: "dbo",
                principalTable: "SystemModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "RoleId",
                principalSchema: "dbo",
                principalTable: "SystemRole",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModule_ModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ModuleId",
                principalSchema: "dbo",
                principalTable: "SystemModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemUser_UserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModule_ModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemRole_RoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModule_ModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemUser_UserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_ModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_UserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_ModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_RoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_SubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.AlterColumn<byte>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "PermissionType",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemSubModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ApplicationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemSubModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemFunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemModule_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemModuleId",
                principalSchema: "dbo",
                principalTable: "SystemModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemRole_ApplicationRoleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "ApplicationRoleId",
                principalSchema: "dbo",
                principalTable: "SystemRole",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "SystemSubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemFunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemModule_SystemModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemModuleId",
                principalSchema: "dbo",
                principalTable: "SystemModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "SystemSubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemUser_ApplicationUserId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "ApplicationUserId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");
        }
    }
}
