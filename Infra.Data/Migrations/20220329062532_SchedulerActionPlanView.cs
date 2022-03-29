using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SchedulerActionPlanView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create View SchedulerActionPlanView
    AS
SELECT        dbo.SchedulerActionPlan.Id, dbo.SchedulerAction.RowId AS ActionRowId, dbo.SchedulerPlan.RowId AS PlanRowId, dbo.SchedulerAction.ActionName, dbo.SchedulerAction.ActionType, 
                         dbo.SchedulerAction.IsActive AS ActionIsActive, dbo.SchedulerPlan.IsActive AS PlanIsActive, dbo.SchedulerActionPlan.LastRun, dbo.SchedulerPlan.Title AS PlanName
FROM            dbo.SchedulerAction INNER JOIN
                         dbo.SchedulerActionPlan ON dbo.SchedulerAction.Id = dbo.SchedulerActionPlan.SchedulerActionId INNER JOIN
                         dbo.SchedulerPlan ON dbo.SchedulerActionPlan.SchedulerPlanId = dbo.SchedulerPlan.Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SchedulerActionPlanView");
        }
    }
}
