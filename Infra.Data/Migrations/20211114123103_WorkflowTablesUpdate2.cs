using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkflowTablesUpdate2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Note",
                schema: "dbo",
                table: "WorkflowMessage",
                newName: "MessageContent");

            migrationBuilder.AddColumn<long>(
                name: "WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "ReturnToStepSequence",
                schema: "dbo",
                table: "WorkflowStep",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ModifierId",
                schema: "dbo",
                table: "WorkflowStep",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStepData_WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData",
                column: "WorkflowStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_ModifierId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "ModifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowStep_SystemUser_ModifierId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "ModifierId",
                principalSchema: "dbo",
                principalTable: "SystemUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowStepData_WorkflowStep_WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData",
                column: "WorkflowStepId",
                principalSchema: "dbo",
                principalTable: "WorkflowStep",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowStep_SystemUser_ModifierId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowStepData_WorkflowStep_WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowStepData_WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowStep_ModifierId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropColumn(
                name: "WorkflowStepId",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropColumn(
                name: "ModifierId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.RenameColumn(
                name: "MessageContent",
                schema: "dbo",
                table: "WorkflowMessage",
                newName: "Note");

            migrationBuilder.AlterColumn<int>(
                name: "ReturnToStepSequence",
                schema: "dbo",
                table: "WorkflowStep",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
