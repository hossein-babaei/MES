using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class ReplyMessageAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ReplyMessageId",
                schema: "dbo",
                table: "Message",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Message_ReplyMessageId",
                schema: "dbo",
                table: "Message",
                column: "ReplyMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Message_Message_ReplyMessageId",
                schema: "dbo",
                table: "Message",
                column: "ReplyMessageId",
                principalSchema: "dbo",
                principalTable: "Message",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Message_Message_ReplyMessageId",
                schema: "dbo",
                table: "Message");

            migrationBuilder.DropIndex(
                name: "IX_Message_ReplyMessageId",
                schema: "dbo",
                table: "Message");

            migrationBuilder.DropColumn(
                name: "ReplyMessageId",
                schema: "dbo",
                table: "Message");
        }
    }
}
