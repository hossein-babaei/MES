using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkflowMessage_WorkflowStep_Update : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EntrySequence",
                schema: "dbo",
                table: "WorkflowStep",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TreeId",
                schema: "dbo",
                table: "WorkflowMessage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntrySequence",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropColumn(
                name: "TreeId",
                schema: "dbo",
                table: "WorkflowMessage");
        }
    }
}
