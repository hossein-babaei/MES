using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupportingTicketAccessRoomUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SupporterUserId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.AddColumn<long>(
                name: "SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SupporterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingRoom_SupportTicketingSupporter_SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "SupporterId",
                principalSchema: "dbo",
                principalTable: "SupportTicketingSupporter",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingRoom_SupportTicketingSupporter_SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropColumn(
                name: "SupporterId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.AddColumn<string>(
                name: "SupporterUserId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");
        }
    }
}
