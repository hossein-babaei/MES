using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class RemoveFunctionRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NavigationMap_SystemFunction_FunctionId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemColumn_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemColumn");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityRoutes_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddForeignKey(
                name: "FK_NavigationMap_SystemFunction_FunctionId",
                schema: "dbo",
                table: "NavigationMap",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemColumn_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SystemColumn",
                column: "SystemFunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRolePermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityRoutes_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SystemSecurityUserPermissions_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");
        }
    }
}
