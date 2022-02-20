using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkflowSteps_RouteId_SetNull : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowStep_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowStep_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RouteId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityRoutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowStep_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowStep_SystemSecurityRoutes_RouteId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RouteId",
                principalSchema: "dbo",
                principalTable: "SystemSecurityRoutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
