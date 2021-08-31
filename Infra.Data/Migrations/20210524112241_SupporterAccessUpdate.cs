using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SupporterAccessUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SupportTicketingSupporter_SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporterAccess_SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropColumn(
                name: "SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_SupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SupporterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SupportTicketingSupporter_SupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SupporterId",
                principalSchema: "dbo",
                principalTable: "SupportTicketingSupporter",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SupportTicketingSupporter_SupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporterAccess_SupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.AddColumn<long>(
                name: "SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SupportTicketingSupporterId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportTicketingSupporterAccess_SupportTicketingSupporter_SupportTicketingSupporterId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "SupportTicketingSupporterId",
                principalSchema: "dbo",
                principalTable: "SupportTicketingSupporter",
                principalColumn: "Id");
        }
    }
}
