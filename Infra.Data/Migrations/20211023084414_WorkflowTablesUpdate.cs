using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkflowTablesUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MessageId",
                schema: "dbo",
                table: "WorkflowRecipient",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_MessageId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "MessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowRecipient_WorkflowMessage_MessageId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "MessageId",
                principalSchema: "dbo",
                principalTable: "WorkflowMessage",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowRecipient_WorkflowMessage_MessageId",
                schema: "dbo",
                table: "WorkflowRecipient");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowRecipient_MessageId",
                schema: "dbo",
                table: "WorkflowRecipient");

            migrationBuilder.DropColumn(
                name: "MessageId",
                schema: "dbo",
                table: "WorkflowRecipient");
        }
    }
}
