using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class TicketRoomEndNyUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropColumn(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropColumn(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.AddColumn<string>(
                name: "EndedByUserId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "FunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SubModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "FunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SystemSubModule_SubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_FunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_SubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropColumn(
                name: "EndedByUserId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.AddColumn<long>(
                name: "SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemSubModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SystemFunction_SystemFunctionId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemFunctionId",
                principalSchema: "dbo",
                principalTable: "SystemFunction",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SystemSubModule_SystemSubModuleId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SystemSubModuleId",
                principalSchema: "dbo",
                principalTable: "SystemSubModule",
                principalColumn: "Id");
        }
    }
}
